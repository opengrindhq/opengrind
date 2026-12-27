## Net each stock, then compare

A stock's records are scattered over three lists, mixed in with everyone else's. A stock can also be missing from any of the lists, and that must count as 0.

The direct way takes one stock at a time. Read all three lists, pick out its records, and work out its difference. This is correct, but every stock reads everything again. With 100,000 records in each list, there may be 300,000 different stocks. That is 90 billion records to read.

### One running total for each stock

A record changes only the stock it names. So one read of the lists is enough, if we keep a running total for every stock as we go.

Add each starting count and each change to its stock's total. That gives the computed count. The question asks for the computed count minus the final count, so take each final count away from the same total. What is left is the difference.

The totals live in a hash map, a table that goes straight from a name to a number. A name with no entry yet starts from 0. That one rule handles a stock missing from any list.

The picture below reads the fourth example. Watch each record land in the row of its own stock. `kiwi` and `plum` join late, and need no special case.

<figure data-figure="running-totals"></figure>

At the end, read along any row. It adds up to that stock's total in the map.

### Report what is left

A total of 0 means the lists agree on that stock. Every other total is a line of the report.

The report must be in name order, and the map holds the names in the order they first appeared. So sort the names, then walk through them.

<figure data-figure="report-in-order"></figure>

Sort the names, not the finished lines. In a line, the colon after the name takes part in the comparison, and a colon comes after every digit. So the line `s10:2` sorts before `s1:5`, although the name `s1` comes before `s10`.

In C++ and Java, the code uses a map that keeps its names sorted. Then no separate sort is needed.

### Why it is correct

Addition gives the same total in any order, so it doesn't matter that other stocks' records come in between. Each record is used once, in the total of the stock it names.

No stock is missed, because every name in any of the lists gets an entry. A common shortcut breaks this. It compares only the stocks on the start list. The picture below runs it on `start = ["a:1"]` and `ending = ["a:1", "b:2"]`, with no transactions.

<figure data-figure="skipped-stock"></figure>

The right answer is `["b:-2"]`: nothing gave us any `b`, and the final list expects 2.

### Cost

Let `n` be the number of records in the three lists together. With a hash map, reading them takes O(n) time on average, one lookup each. There are at most `n` names to sort, so the whole takes O(n log n) time. A sorted map pays for the order at each lookup instead, O(log n) every time, and the total is the same. The map holds one total for each name, which is O(n) space.
