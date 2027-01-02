## Keep one of each, then sort

A value can repeat anywhere in the list, and the report may hold it only once. So for each number we must know whether we have already kept it.

The simplest way is to keep a second list of the values found so far. For each number, read through that list. If the number isn't there, add it at the end. When everything is read, sort the second list and put the count of its values in front.

This is correct but slow. When all 100,000 numbers differ, the second list keeps growing and every number is compared with all of it. That is about five billion comparisons, so the time is O(n²).

Only one question is asked each time: "is this value here already?" A **hash set** answers it without reading through its values. It works out where a value belongs from the value itself. One lookup takes constant time on average, however many values the set holds.

A set also never stores the same value twice. So we don't need to ask at all: add every number, and a repeat changes nothing.

The picture below reads the first example, `nums = [4, 4, 2, 9, 2, 7]`. Watch the set when a repeat arrives.

<figure data-figure="gather"></figure>

Six numbers went in, and four values are left. The next picture turns them into the report: sort, count, then put the count in front.

<figure data-figure="finish"></figure>

### Why it's correct

The first time a value is read, it isn't in the set, so it joins. Nothing is ever removed, so no value is lost. Every later copy finds it there and changes nothing. So the set holds each different value exactly once, and counting its values gives the right count. Sorting changes only the order.

### Where it goes wrong

The common mistake is to drop the repeats and stop there, with the values in the order they were first seen. The picture below does this on the test `first-seen-trap`, `nums = [9, 4, 9, 1]`.

<figure data-figure="first-seen"></figure>

The first example's list is out of order too, so it also catches this. A list that is already ascending, such as the test `increasing`, hides it.

A set's own order is no help either. Some sets give small numbers back in order by luck, and that luck ends with negative or large values.

In JavaScript, a plain `sort()` compares numbers as text and puts -1 before -10. The test `negatives-and-zero` catches it. Pass `(a, b) => a - b` to compare them as numbers.

### Cost

Reading the list takes O(n) time on average, one addition to the set per number. Sorting takes O(n log n) when most values differ, and that is the largest part. So the time is O(n log n).

The set doesn't remove the cost of the sort. It removes the slow search for repeats. It also leaves less to sort: a long list with only seven different values sorts just seven.

The set, the sorted values and the report each hold at most one entry per number, plus the count. So the space is O(n).
