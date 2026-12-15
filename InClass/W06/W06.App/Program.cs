using System;
using W06.Library;

var city = new Library("City Library");
LibraryCopy book = city.AddCopy("Clean Code");
MagazineCopy mag = city.AddMagazine("Bilim ve Teknik", 695);
ReferenceCopy atlas = city.AddReference("World Atlas");

var ada = new Member("M-01", "Ada");
var alan = new Member("M-02", "Alan");

Console.WriteLine(city.TryLend(mag, ada, 10));
Console.WriteLine(city.TryLend(atlas, alan, 12));

foreach (LibraryCopy copy in city.Copies)
{
    Console.WriteLine($"{copy} | 3 days late: {copy.LateFee(3):F2} TL");
}
