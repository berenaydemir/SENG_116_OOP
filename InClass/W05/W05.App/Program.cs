using System;
using W05.Library;

var city = new Library("City Library");
LibraryCopy book = city.AddCopy("Clean Code");
MagazineCopy mag = city.AddMagazine("Bilim ve Teknik", 695);
ReferenceCopy atlas = city.AddReference("World Atlas");

var ada = new Member("M-01", "Ada");
Console.WriteLine(city.TryLend(mag, ada, 10));
Console.WriteLine(book.Describe());
Console.WriteLine(mag.Describe());
Console.WriteLine(atlas.Describe());
