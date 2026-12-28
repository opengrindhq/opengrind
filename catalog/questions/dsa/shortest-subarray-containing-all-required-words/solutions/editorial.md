## Sliding window with counts

It is easy to tell when a run holds every required word. What's hard is knowing that no shorter run does.

The simplest way is to try every start. Walk right from it until every required word is in, and stop there, because going further only makes the run longer. Keep the shortest length. That is correct, but each walk reads most of what the last walk read. With 100,000 words that can be about 5 billion reads, or O(n²) time.

### Keep the run and trim it

When a run works, don't throw it away. Its next start needs only one change: drop the leftmost word. Then ask whether the run still works.

To answer that without reading the run again, keep `counts`: how many copies of each required word the run holds. The number of required words with at least one copy is `covered`. The run works when `covered` equals the number of required words.

For each new word on the right:

1. If it is required, raise its count. If the count was 0, raise `covered` too.
2. While the run works, note its length if it is the shortest so far. Then drop the leftmost word.
3. If the dropped word is required, lower its count. If the count falls to 0, lower `covered`, and the trimming stops.

The picture below runs this on `tea, nut, tea, nut, egg, tea`, where tea and egg are required. The grid has a cell for every run: its row is the start, its column the end. Watch what happens after egg joins. Three words go, each for a different reason: a tea with a second copy, a nut nobody asked for, and then the only tea.

<figure data-figure="trim"></figure>

Growing on the right and trimming on the left like this is called a sliding window.

### Why nothing is missed

A start is dropped only after its run has worked and been measured. That was the first end where it worked, so any later end makes a longer run. The start is finished, and `left` never has to move back.

When the trimming stops, a required word is missing. Every later start with this end lacks that word too. So no shorter run with this end can work.

If the run never works, nothing is measured and `best` stays -1.

### The traps

Don't return the first run that works. The picture below does that on `a, x, x, b, a, b`, where a and b are required.

<figure data-figure="first-cover"></figure>

Don't use a set in place of the counts. On `p, p, p, q` with p and q required, dropping the first p would remove p from the set, though two copies are still in the run. The trimming stops too soon, and the code returns 4. The answer is 2.

### Cost

There is a loop inside the loop, but `left` only moves forward. Each word joins the run once and leaves at most once, so there are at most 2n moves. Each takes constant work, so the time is O(n). The counts hold only the k required words, so the space is O(k).
