## Scan every copy on each call

One rent changes two answers at once. The copy leaves its movie's search list and joins the report. Later it comes back.

The simplest design keeps one list of copies and notes which are rented. A search reads the whole list, keeps the free copies of its movie and sorts them. A report does the same for the rented copies. Both return the first five.

The picture below runs the first example. Watch the brace: it marks the copies each call reads.

<figure data-figure="scan"></figure>

This is correct, because it looks at every copy each time. Renting and dropping take O(1) time. A search or a report takes O(c log c), where `c` is the number of copies. With 100,000 copies and 100,000 calls, that is billions of reads. Space is O(c).

Each answer needs five copies at most, yet every copy is read to find them.

## Heaps per movie with lazy deletion

A search wants the cheapest free copies of one movie. So give each movie a heap: a structure that keeps its smallest entry in front, and takes O(log c) time to add an entry or remove the front one. An entry is a price and a shop, so equal prices go to the smaller shop. One more heap holds the rented copies, by price, shop and movie.

Now rent a copy. Its entry could be anywhere in its movie's heap, and finding it would take a search. So leave it there. Keep a set of the copies that are rented now, and check each entry against it when the entry reaches the front. **An out-of-date entry can only do harm at the front, and there it costs little to spot and remove.** This is called lazy deletion.

The picture below shows one search in the fourth example. Two of the movie's seven copies are rented. Watch which entries are looked at, and which one never is.

<figure data-figure="looks"></figure>

The five kept entries were taken out of the heap, but their copies are still free. So the search puts them back. A report works the same way on the rented heap, and there an entry is out of date when its copy is free again.

### Don't add an entry twice

When a copy comes back, does its movie's heap need a new entry? That depends on whether a search has thrown the old one away. The picture below shows what happens if we always add one, when shop 1's copy is rented and dropped straight away.

<figure data-figure="twice"></figure>

So for each heap, keep a set of the copies that have an entry in it. Add an entry only when the copy has none, and update the set when an entry is thrown away.

The picture below runs the whole fourth example. Shop 1's copy of movie 4 is dropped twice. The first time its old entry is still waiting. The second time it is gone, so a new one is added.

<figure data-figure="session"></figure>

### Why it's correct

Every free copy has exactly one entry in its movie's heap, and every rented copy has exactly one in the rented heap. A rent or a drop adds the entry if it is missing. A search or a report throws away only entries that are out of date.

The heap hands entries out in the order the question asks for. So the first five that pass the check are the answer. Any entry behind them comes later in that order.

### Cost

Building the heaps takes O(c) time in Python, or O(c log c) when entries are added one by one. A rent or a drop adds at most one entry, in O(log c) time.

One search may throw away many entries. But each of those was added once, by the constructor or by one earlier call. So a call takes O(log c) time amortized, meaning averaged over all the calls. The five entries that are put back cost O(log c) as well.

A copy has at most one entry in each of two heaps, so space is O(c).
