using System.Collections.Concurrent;
using System.Diagnostics;

namespace randRec
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var rand = new Random();
            for (int i = 0; i < 10; i++)
            {
                var receptions =
                Enumerable.Range(1, 500000)
                    .SelectMany(pid =>
                        Enumerable.Range(1, rand.Next(0, 100))
                    .Select(rid => new { PatientId = pid, ReceptionStart = new DateTime(2017, 06, 30).AddDays(-rand.Next(1, 500)) })).ToList();

                var patients = Enumerable.Range(1, 500000).Select(pid => new { Id = pid, Surname = string.Format("Иванов{0}", pid) }).ToList();

                var stopwatch = Stopwatch.StartNew();

                var filteredReceptions =
                    receptions.Where(i => i.ReceptionStart < new DateTime(2017, 01, 01))
                              .Select(i => i.PatientId)
                              .Distinct()
                              .Join(patients,
                                    patientId => patientId,
                                    patient => patient.Id,
                                    (patientId, patient) => patient)
                              .ToList();

                Console.WriteLine($"Фильтрация с помощью Linq и join: {stopwatch.ElapsedMilliseconds} мс");
            }
            GC.Collect();
            GC.WaitForFullGCApproach();


            for (int i = 0; i < 10; i++)
            {
                var receptions =
                    Enumerable.Range(1, 500000)
                        .SelectMany(pid =>
                            Enumerable.Range(1, rand.Next(0, 100))
                        .Select(rid => new { PatientId = pid, ReceptionStart = new DateTime(2017, 06, 30).AddDays(-rand.Next(1, 500)) })).ToList();

                var patients = Enumerable.Range(1, 500000).Select(pid => new { Id = pid, Surname = string.Format("Иванов{0}", pid) }).ToList();

                var stopwatch = Stopwatch.StartNew();

                var patientWithFilter =
                    receptions.Where(i => i.ReceptionStart < new DateTime(2017, 01, 01))
                              .Select(i => i.PatientId)
                              .Distinct()
                              .ToHashSet();

                var result = patients.Where(i => patientWithFilter.Contains(i.Id)).ToList();

                Console.WriteLine($"Фильтрация с помощью HashSet: {stopwatch.ElapsedMilliseconds} мс");
            }

            GC.Collect();
            GC.WaitForFullGCApproach();

            for (int i = 0; i < 10; i++)
            {
                var receptions =
                Enumerable.Range(1, 500000)
                    .SelectMany(pid =>
                        Enumerable.Range(1, rand.Next(0, 100))
                    .Select(rid => new { PatientId = pid, ReceptionStart = new DateTime(2017, 06, 30).AddDays(-rand.Next(1, 500)) })).ToList();

                var patients = Enumerable.Range(1, 500000).Select(pid => new { Id = pid, Surname = string.Format("Иванов{0}", pid) }).ToList();

                var stopwatch = Stopwatch.StartNew();

                var thresholdDate = new DateTime(2017, 01, 01);
                var patientIds = new HashSet<int>(500000);

                foreach (var reception in receptions)
                {
                    if (reception.ReceptionStart < thresholdDate)
                    {
                        patientIds.Add(reception.PatientId);
                    }
                }

                var result = new List<dynamic>(patientIds.Count);
                foreach (var patient in patients)
                {
                    if (patientIds.Contains(patient.Id))
                    {
                        result.Add(patient);
                    }
                }

                Console.WriteLine($"Фильтрация с помощью HashSet без Linq: {stopwatch.ElapsedMilliseconds} мс");
            }

            GC.Collect();
            GC.WaitForFullGCApproach();

            for (int i = 0; i < 10; i++)
            {
                var receptions =
                Enumerable.Range(1, 500000)
                    .SelectMany(pid =>
                        Enumerable.Range(1, rand.Next(0, 100))
                    .Select(rid => new { PatientId = pid, ReceptionStart = new DateTime(2017, 06, 30).AddDays(-rand.Next(1, 500)) })).ToList();

                var patients = Enumerable.Range(1, 500000).Select(pid => new { Id = pid, Surname = string.Format("Иванов{0}", pid) }).ToList();

                var stopwatch = Stopwatch.StartNew();

                var thresholdDate = new DateTime(2017, 01, 01);
                var patientIds = new ConcurrentBag<int>();

                Parallel.ForEach(receptions, reception =>
                {
                    if (reception.ReceptionStart < thresholdDate)
                    {
                        patientIds.Add(reception.PatientId);
                    }
                });

                var patientWithFilter = patientIds.Distinct().ToHashSet();
                var result = patients.Where(i => patientWithFilter.Contains(i.Id)).ToList();

                Console.WriteLine($"Фильтрация с помощью Parallel: {stopwatch.ElapsedMilliseconds} мс");
            }

            GC.Collect();
            GC.WaitForFullGCApproach();
        }
    }
}
