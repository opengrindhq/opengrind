## Try every break

Each line is a run of consecutive words, so a plan is just a list of places where lines end. Trying every plan and keeping the cheapest is correct. Packing lines greedily looks natural, but a full first line can leave a short word alone on the next line with a big gap. Still, a row of 300 words has far too many plans to check one by one.

## Build the answer from the end

Once you know where the line starting at word `start` ends, the rest of the row is a smaller copy of the same question. So let `best[start]` be the least cost for the words from `start` to the end. The empty tail costs nothing, so `best[n]` is 0.

To fill `best[start]`, try every `end` such that the words from `start` through `end` fit within the width. That line costs its unused space cubed, and we add `best[end + 1]`. Keep the smallest total. The answer is `best[0]`.

Each entry only looks at later entries, so filling the table from the end works. Take the first example, `one two three four` with width 9:

- `best[3]`, the word four alone: spare 5, cost 125, so 125.
- `best[2]`, three: spare 4, cost 64, plus `best[3]` gives 189.
- `best[1]`, two: alone it costs 216 plus 189, which is 405. "two three" has spare 0, cost 0, plus `best[3]` gives 125. The smaller is 125.
- `best[0]`, one: alone it costs 216 plus 125, which is 341. "one two" has spare 2, cost 8, plus `best[2]` gives 197. The smaller is 197.

The answer is 197.

Complexity: a line holds at most about (width + 1) / 2 words, so each start checks at most about 50 ends at width 100. Time is O(n * width) and space is O(n) for the table.
