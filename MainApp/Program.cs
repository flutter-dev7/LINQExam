using MainApp.Models;

List<Person> people = new List<Person>
{
    new Person{Id = 1, Name = "Ismoil", Age = 16, CityId = 1},
    new Person{Id = 2, Name = "Ali", Age = 25, CityId = 1},
    new Person{Id = 3, Name = "Ahmad", Age = 18, CityId = 2},
    new Person{Id = 4, Name = "Abdullo", Age = 29, CityId = 4},
    new Person{Id = 5, Name = "Muhammad", Age = 22, CityId = 5},
    new Person{Id = 6, Name = "Alice", Age = 19, CityId = 3},
};

List<City> cities = new List<City>
{
    new City {Id = 1, Name = "Dushanbe", Population = 200_000, CountyId = 1},
    new City {Id = 2, Name = "Kulob", Population = 150_000, CountyId = 1},
    new City {Id = 3, Name = "Tashkent", Population = 250_000, CountyId = 2},
    new City {Id = 4, Name = "Pekin", Population = 5_000_000, CountyId = 3},
    new City {Id = 5, Name = "Dehli", Population = 12_000_000, CountyId = 4},
    new City {Id = 6, Name = "Kabul", Population = 500_000, CountyId = 5},
};

List<Country> countries = new List<Country>
{
    new Country {Id = 1, Name = "Tajikistan"},
    new Country {Id = 2, Name = "Uzbekistan"},
    new Country {Id = 3, Name = "China"},
    new Country {Id = 4, Name = "India"},
    new Country {Id = 5, Name = "Afganistan"},
};

// Task 1
// var result = people
//     .Join(cities,
//     p => p.CityId,
//     c => c.Id,
//     (p, c) => new
//     {
//         PersonName = p.Name,
//         CityName = c.Name,
//         Population = c.Population
//     })
//     .Where(x => x.Population > 3_000_000)
//     .ToList();

// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.PersonName} - {item.CityName} - {item.Population}");
// }


// Task 2
// var averagePopulationInCountry = cities
//     .Join(countries,
//     c => c.CountyId,
//     ct => ct.Id,
//     (c, ct) => new
//     {
//         Population = c.Population
//     }).Average(c => c.Population);

// System.Console.WriteLine(averagePopulationInCountry);

// var result = cities
//     .Where(c => c.Population > averagePopulation)
//     .ToList();

// System.Console.WriteLine($"Average: {averagePopulation}");

// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.Name} - {item.Population}");
// }


// Task 3
// var result = cities
//     .Join(countries,
//     c => c.CountyId,
//     ct => ct.Id,
//     (c, ct) => new { c, ct })
//     .GroupBy(x => x.ct.Name)
//     .Select(g => new
//     {
//         CountryName = g.Key,
//         CityName = g.Select(x => x.c.Name),
//         Population = g.Max(x => x.c.Population),
//     }).OrderByDescending(x => x.Population);

// foreach (var item in result)
// {
//     foreach (var c in item.CityName)
//     {

//     System.Console.WriteLine($"{item.CountryName} - {c} - {item.Population}");
//     }
// }


// Task 4
// var result = (from p in people
//              join c in cities on p.CityId equals c.Id
//              join ct in countries on c.CountyId equals ct.Id
//              select new
//              {
//                  PersonName = p.Name,
//                  CityName = c.Name,
//                  CountryName = ct.Name
//              }).ToList();

// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.PersonName} - {item.CityName} - {item.CountryName}");
// }


// Task 5
// var aliceName = people.FirstOrDefault(p => p.Name == "Alice");

// if (aliceName != null)
// {
//     var result = cities
//         .Join(people,
//         c => c.Id,
//         p => p.CityId,
//         (c, p) => new
//         { c, p })
//         .Where(x => x.p.Id == aliceName.Id)
//         .Select(x => new
//         {
//             CityName = x.c.Name,
//             PersonName = x.p.Name
//         }).ToList();

//     foreach (var item in result)
//     {
//         System.Console.WriteLine($"{item.PersonName} - {item.CityName}");
//     }
// }


// Task 6
// var result = cities
//     .Join(people,
//     c => c.Id,
//     p => p.CityId,
//     (c, p) => new {c, p})
//     .GroupBy(x => x.c.Name)
//     .Select(g => new
//     {
//         CountryName = g.Key,
//         PersonAge = g.Max(x => x.p.Age)
//     }).ToList();

// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.CountryName} - {item.PersonAge}");
// }


// Task 7
// var result = people
//     .Join(cities,
//     p => p.CityId,
//     c => c.Id,
//     (p, c) => new { p, c })
//     .Join(countries,
//     pe => pe.c.CountyId,
//     ct => ct.Id,
//     (pe, ct) => new { pe, ct })
//     .GroupBy(x => x.ct.Name)
//     .Select(g => new
//     {
//         CountryName = g.Key,
//         Population = g.Sum(x => x.pe.c.Population),
//         PersonName = g.Select(x => x.pe.p.Name)
//     }).OrderByDescending(x => x.Population).First();


// foreach (var p in result.PersonName)
// {
//     System.Console.WriteLine($"{result.CountryName} - {result.Population} - {p}");
// }


// Task 8
// Console.Write("Enter N: ");
// int n = Convert.ToInt32(Console.ReadLine());

// var result = people
//     .Join(cities,
//     p => p.CityId,
//     c => c.Id,
//     (p, c) => new
//     {
//         PersonName = p.Name,
//         CountryName = c.Name
//     })
//     .Where(x => x.CountryName.Length == n)
//     .Select(x => new
//     {
//         PersonName = x.PersonName
//     }).ToList();

// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.PersonName}");
// }


// Task 9
// var result = people
//     .Join(cities,
//     p => p.CityId,
//     c => c.Id,
//     (p, c) => new { p, c })
//     .Join(countries,
//     pe => pe.c.CountyId,
//     ct => ct.Id,
//     (pe, ct) => new { pe, ct })
//     .GroupBy(x => x.ct.Name)
//     .Select(g => new
//     {
//         CountryName = g.Key,
//         PersonAge = g.Min(x => x.pe.p.Age)
//     }).ToList();

// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.CountryName} - {item.PersonAge}");
// }


// Task 10
// Console.Write("Enter startAge: ");
// int startAge = Convert.ToInt32(Console.ReadLine());

// Console.Write("Enter endAge: ");
// int endAge = Convert.ToInt32(Console.ReadLine());

// var result = cities
//     .Join(people,
//     c => c.Id,
//     p => p.CityId,
//     (c, p) => new
//     {
//         CityName = c.Name,
//         p
//     })
//     .Where(x => x.p.Age >= startAge && x.p.Age <= endAge)
//     .GroupBy(x => x.CityName)
//     .OrderByDescending(g => g.Count())
//     .Select(g => new
//     {
//         CityName = g.Key,
//         PeopleCount = g.Count()
//     })
//     .First();

// System.Console.WriteLine($"{result.CityName} - {result.PeopleCount}");


// Task 11
// var result = cities
//     .Join(people,
//     c => c.Id,
//     p => p.CityId,
//     (c, p) => new
//     {
//         CityName = c.Name,
//         PeopleName = p.Name
//     })
//     .GroupBy(x => x.CityName)
//     .Select(g => new
//     {
//         CityName = g.Key,
//         PeopleCount = g.Count()
//     })
//     .Where(x => x.PeopleCount > 2)
//     .ToList();

// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.CityName} - {item.PeopleCount}");
// }


// Task 12
// var result = cities
//     .Join(countries,
//     c => c.CountyId,
//     ct => ct.Id,
//     (c, ct) => new
//     {
//         CountryName = ct.Name,
//         c
//     })
//     .Where(x => x.c.Population < 1_000_000)
//     .GroupBy(x => x.CountryName)
//     .Select(g => new
//     {
//         CountryName = g.Key,
//         CityWithPopulationLess1M = g.Count()
//     }).ToList();

// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.CountryName} - {item.CityWithPopulationLess1M}");
// }


// Task 13
// var averageAge = people.Average(p => p.Age);

// var result = people
//     .Where(p => p.Age > averageAge)
//     .ToList();

// System.Console.WriteLine($"Average: {averageAge}");
// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.Name} - {item.Age}");
// }


// Task 14
// var result = cities
//     .Join(people,
//     c => c.Id,
//     p => p.CityId,
//     (c, p) => new {c, p})
//     .GroupBy(x => x.c.Name)
//     .Select(g => new
//     {
//         CityName = g.Key,
//         PeopleCount = g.Count() 
//     }).ToList();

// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.CityName} - {item.PeopleCount}");
// }


// Task 15
// var result = cities
//     .Join(people,
//     c => c.Id,
//     p => p.CityId,
//     (c, p) => new {c, p})
//     .Join(countries,
//     pe => pe.c.CountyId,
//     ct => ct.Id,
//     (pe, ct) => new
//     {
//         CountryName = ct.Name,
//         pe
//     }).GroupBy(x => x.CountryName)
//     .Select(g => new
//     {
//         CountryName = g.Key,
//         PeopleCount = g.Count()
//     }).ToList();

// foreach (var item in result)
// {
//     System.Console.WriteLine($"{item.CountryName} - {item.PeopleCount}");
// }