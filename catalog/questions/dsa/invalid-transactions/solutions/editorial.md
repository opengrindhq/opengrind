## Compare every pair

The amount rule is easy: look at one record and decide. The city rule is harder, because the record that makes this one suspicious can be anywhere in the list, before it or after it.

So compare each record with every other one. A match has the same name, a different city, and a time at most 60 minutes away. One match is enough, so stop there and move on to the next record.

The picture below runs this on the first example. Watch what each cross says about the names.

<figure data-figure="every-pair"></figure>

Records 0 and 1 match each other, so each is found in its own row. Checking only the records that come later would miss one of the two. On the test `out-of-order`, that mistake returns one record when both are suspicious.

There are up to n² comparisons, so this is O(n²) time. The split records take O(n) space. With 1,000 records that is about a million comparisons, which is fine here. But most of them compare two different names, and those can never match.

## Group by name and slide a window

Only records with the same name can match. So split the records by name first, and never compare across names. The amount rule needs one record only, so check it on the way.

<figure data-figure="by-name"></figure>

One name can still have many records. Sort them by time. Now the records within 60 minutes of any one record sit side by side, as one run. That run is the window.

We don't need to compare with each record in the window. We only need to know whether one of them is in another city. So keep a count for each city. The window's size minus the count for this record's own city is the number of records elsewhere. If that is above zero, the record is suspicious.

The picture below walks each name's records in time order. Watch the counts change as records enter and leave.

<figure data-figure="slide"></figure>

Look at ann's record at 100. The next one, at 130, is also in oslo. The match is the one after that, at 160. Checking only the neighbours in time order would miss it. The counts see the whole window.

### Why nothing is missed

The next record in the list is never earlier, so its window never starts or ends earlier either. A record that has dropped out is too old for every later record as well. So each record enters the window once and leaves at most once, and the counts always describe exactly the records within 60 minutes.

The record itself is in the window too. It is in its own city, so the subtraction takes it away.

Exactly 60 minutes counts. A window that leaves out its two edges fails on the test `exact-hour-apart`.

### Cost

Sorting the groups takes O(n log n) time. After that, each record enters and leaves the window at most once, so the walk is O(n). The total is O(n log n) time. The groups and the counts take O(n) space.
