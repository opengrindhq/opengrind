## Collect the starting cities, then find the first city that never starts a path

Every city except the destination has a path leaving it. So the destination is the only city that never appears as the start of a path. Build a set of all starting cities. Then look at the ending city of each path. The first ending city that is not in the set is the destination.

Walk through the third example, `paths = [["Q", "Ibiza"], ["Ibiza", "Lisbon"], ["P", "Q"], ["Lisbon", "Porto"]]`:

- The starting cities are Q, Ibiza, P and Lisbon. Put them in the set.
- The first ending city is Ibiza. It is in the set, so skip it.
- Next is Lisbon. It is in the set, so skip it.
- Next is Q. It is in the set, so skip it.
- Next is Porto. It is not in the set, so Porto is the destination.

The answer is `"Porto"`.

Building the set takes one pass over the paths, and the second pass does one lookup per path. That is O(n) time and O(n) space for n paths. Names are compared exactly, so "Paris" and "paris" are different cities.
