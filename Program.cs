IEnumerable<object> collection = [1,"abcd",2,3,4,5];
IEnumerable<object> collectionObj = [1, 2, 3, 4, 5];
IEnumerable<int> collectionInt = [1, 2, 3, 4, 5, 6];
IEnumerable<List<int>> collectionList = [[1, 2, 3], [4, 5, 6]];

//Filtering: where, ofType
//collectionInt.Where(x=>x>2).Dump();
collection.OfType<int>().Dump();
collection.OfType<string>().Dump();

//Partitioning: Skip, Take, SkipLast, TakeLast, SkipWhile, TakeWhile
collectionInt.Skip(3).Dump(); //skips first 3 elements 
collectionInt.Take(3).Dump(); //Takes first 3 elements

collectionInt.TakeLast(3).Dump("TakeLast"); //take the last 3 elements
collectionInt.SkipLast(3).Dump("SkipLast"); // skips the last 3 elements

collectionInt.SkipWhile(x => x < 3).Dump("Skip While"); // it skips while the condition(predicate returns true)
collectionInt.TakeWhile(x => x < 3).Dump("Take While"); //if take while the condition(predicate returns true)


//Projection: select(With Index), selectMany (With Index),Cast ,Chunk
collectionInt.Select(x => x.ToString()).Dump();
collectionInt.Select((x,i)=> $"{i} . {x}").Dump(); //if we want index as well

collectionList.Select((x,i)=> $"{i} . {x}").Dump(); //This will give index and list itself like
//"0 . System.Collections.Generic.List`1[System.Int32]" │
//"1 . System.Collections.Generic.List`1[System.Int32]" 

collectionList.SelectMany(x => x).Dump(); // this is for printing all the elements (1,2,3,4,5,6)
collectionList
    .SelectMany((x,i) => x.Select(x => $"{i}. {x}".ToString()))
    .Dump();

collectionInt.Cast<object>().Dump(); //cast is to conver the type

collectionInt.Chunk(3).Dump();


//Immediate Execution:Immediate execution means the query runs right away, and the results are calculated and stored immediately
//Deferred Execution:Deferred execution means the query is not executed when it is defined, but rather when the query variable is iterated (e.g., in a foreach loop).

//Existence or Quantity Checks: Any(Immediate execution), All (Immediate execution), Contains(Immediate Execution)

collectionInt.Any(x => x > 2).Dump(); //prints out 3, checks serially from start which matches the predicate , if matched then returns true and stops further, else returns false

collectionInt.All(x => x > 2).Dump(); //checks if all element in collection matches the predicate, if yes then returns true else returns false
collectionInt.Contains(3).Dump(); //check if 3 is in collection , if yes then returns true else false

//Sequence Manipulation: Append, Prepend
collectionInt.Append(7).Dump();
collectionInt.Prepend(0).Dump();

//Aggregation Methods: Count, TryGetNonEnumeratedCount, Max, MaxBy, Min, Min by,Sum Average, Aggregate,LongCount{all are immediate execution}
collectionInt.Count().Dump();
collectionInt.Where(x => x > 3).Count().Dump();

bool result = collectionInt.TryGetNonEnumeratedCount(out var count).Dump();   //if i only want to count the elements in collection without haing to iterate over the collection
Console.WriteLine(result);

collectionInt.Max().Dump();
collectionInt.Max(x=>x*-1).Dump();
collectionInt.MaxBy(x=>x*-1).Dump(); //maxby who? 1
collectionInt.Min().Dump();
collectionInt.MinBy(x=>x*-1).Dump(); //minby who? 6

collectionInt.Sum().Dump();
collectionObj.Sum(x=>(int)x).Dump();

collectionInt.Average().Dump();
collectionObj.Average(x => (int)x).Dump();

collectionInt.LongCount().Dump("LongCount"); //same as count but return type is long

collectionInt.Aggregate((x, y) => x + y).Dump(); //here initially x will be 1 and y will be 2, then x+y = 3, for next iteration, y=3(next element), x=3(result of x+y)
//overload 1:
collectionInt
    .Select(x => x.ToString())
    .Aggregate((x, y) => $"{x}, {y}")
    .Dump();
//overload 2:
collectionInt
    .Aggregate(10, (x, y) => x + y) //10 is the seed value
    .Dump();

//overload 3:
collectionInt
    .Aggregate(10, (x, y) => x + y, x => (float)x / 2)
    .Dump();
//Element Operators: First, FirstOrDefault,Single,SingleOrDefault,Last,LastOrDefault,ElementAt,ElementAtOrDefault (all are Immediate execution),DefaultIfEmpty(Deferred)

collectionInt.First().Dump("First"); 
//The problem with First method is that if the collection is null it will throw and exception(InvalidOperationException)
collectionInt.FirstOrDefault().Dump("FirstOrDefault");
//here if the collection is empty ,then it will throw default value of the type of collection, or we can also throw our own default value as:
collectionInt.FirstOrDefault(-1).Dump(); //here -1 will be default value which will be thrown if the collection is empty

//collectionInt.Single().Dump(); //single() method is used to return a single value from a collection( collection must also contain single value otherwise it will throw invalidOperationException)
//collectionInt.SingleOrDefault().Dump(); // This method will throw a default value if the collection is empty, and if collection contains 1 element it will throw that element, if collection has more number of elements then it will throw InvalidOperationException)

collectionInt.Last().Dump("Last"); //returns the last element if present in collection, if collection is empty then it will return Invalid OperationException.
collectionInt.LastOrDefault().Dump("LastOrDefault"); // returns the last element if present in colleciton, if collection is empty , it will return default value

collectionInt.ElementAt(1).Dump(); //Gives the element at index 1, if the element doesnot exist in the given index then it will throw IndexOutOfBound Exception
collectionInt.ElementAtOrDefault(10).Dump(); //Gives element at index 10 if available, if not it will throw default value

collectionInt.DefaultIfEmpty().Dump(); //if the collection has element, it doesnot changes any element, but if collection is empty, it adds the default element to the collection


IEnumerable<Person>People = [
    new("You",22),
    new("Me",23),
    new("Them",15)
];
//Conversion Methods: ToArray,ToList,ToDictionary,ToHashSet,ToLookup {all are immediate execution}
collectionInt.ToArray().Dump("Array");
collectionInt.ToList().Dump("List");
collectionInt.ToDictionary(key => key, value => value).Dump("Dictionary");
collectionInt.ToHashSet().Dump();

People.ToLookup(x => x.Age)[15].Single().Name.Dump("LookUp");

People.MaxBy(x => x.Age).Dump();

//Generation Methods: AsEnumerable(Deferred), AsQueryable(Deferred), Range(Immediate), Repeat(Immediate), Empty(Immediate)

List<Person> collectionPeoples =
[
    new("You", 15),
    new("Me", 16),
    new("Them", 17)
    
];
var foo = collectionPeoples.AsEnumerable();
var goo = collectionPeoples.AsQueryable();
foo.Select(x => x.Age).Dump();

IEnumerable<int> collectionRange = Enumerable.Range(0, 100); //this will generate numbers from 0 upto 100 counts sequentially
collectionRange.Dump();
IEnumerable<int> collectionRepeat = Enumerable.Repeat(0, 100);// this will repeat 0 --100 times
collectionRepeat.Dump();
IEnumerable<int> collectionEmpty = Enumerable.Empty<int>(); //creates an epmty enumerable of type int
collectionEmpty.Dump();

//Set Operations: Distinct, DistinctBy,Union,Intersect,Except, ExceptBy, IntersectBy, UnionBy, SequenceEqual (Immediate execution)
IEnumerable<People> CollectionPeopleId =
[
    new(0, "You", 12),
    new(1, "Me", 22),
    new(1,  "Them", 15)
    
];
collectionInt.Distinct().Dump();
CollectionPeopleId.DistinctBy(x => x.id).Dump();

IEnumerable<int> collection1 = [1, 2, 3];
IEnumerable<int> collection2 = [2, 3, 4];

collection1.Union(collection2).Dump("Union");
collection1.Intersect(collection2).Dump("Intersect");
collection1.Except(collection2).Dump("Except");

IEnumerable<People> collectionPeople1 = [new(0, "You", 22), new(1, "Me", 22)];
IEnumerable<People> collectionPeople2 = [new(0, "You", 22)];

collectionPeople1.UnionBy(
    collectionPeople1, people => people.id).Dump("Union");

collectionPeople1.IntersectBy(
    collectionPeople2.Select(x => x.id),
    (people => people.id)).Dump("Intersect");

collectionPeople1.ExceptBy(
    collectionPeople2.Select(x => x.id),
    (people => people.id)).Dump("Except");

collection1.SequenceEqual(collection2).Dump(); //compares if the elements sequences in collection are equal or not, if equal returns true else false

//Joining and Grouping: Zip, Join, GroupJoin,Concat, GroupBy
IEnumerable<int> collectionInteger = [1, 2, 3];
IEnumerable<string> collectionString = ["a", "b", "c"];

collectionInteger.Zip(collectionString).Dump(); //creates a tuple of item and value of matching orders of elements between two collections, we could also do this operation for more than one collection

IEnumerable<Product> collectionProduct = [new(0, "Shoes"), new(1, "Glasses")];

collectionPeople1.Join(
    collectionProduct,
    people => people.id,
    product => product.PeopleId,
    (people,product)=> $"{people.Name} bought {product.Name}").Dump();

collectionPeople1.GroupJoin(
    collectionProduct,
    people => people.id,
    product => product.PeopleId,
    (people,products)=> $"{people.Name} bought {string.Join(',',products)}").Dump();

collection1.Concat(collection2).Dump();

collectionPeople1.GroupBy(x => x.Age).Dump();

//Sorting: OrderBy,OrderByDescending,ThenBy,ThenByDescending,Reverse , Order,OrderDescending

IEnumerable<int> numbers = [5, 2, 9, 1, 7];
IEnumerable<string> names = ["Ram", "Shyam", "Hari", "Sita"];
numbers.OrderBy(x => x).Dump();
numbers.OrderByDescending(x => x).Dump();
var data = new[]
{
    new { Name = "Ram", Age = 20 },
    new { Name = "Hari", Age = 20 },
    new { Name = "Shyam", Age = 22 }
};

data.OrderBy(x => x.Age)
    .ThenBy(x => x.Name)
    .Dump();

data.OrderBy(x => x.Age)
    .ThenByDescending(x => x.Name)
    .Dump();

numbers.Reverse().Dump();

numbers.Order().Dump();

record Person(string Name, int Age); 
record People(int id, string Name, int Age);

record Product(int PeopleId, string Name);

