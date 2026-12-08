## Mark every moment

Start with the earliest busy time and the latest one. Mark every unit of time that some worker is busy, then read off the runs of unmarked time that sit between two marked ones. It is correct, because it looks at every moment. But the time span can be 10^8 long, so it is far too slow for the largest inputs. Time is O(T) for a span T, and space is O(T).

## Sort and merge

Put all the busy blocks, from every worker, in order by start. Walk through them once. Each block either starts after everything kept so far has ended, in which case it begins a new kept block, or it starts at or before the end of the last kept block, in which case it folds in. Folding keeps the later of the two ends, because a short block inside a long one must not shorten it. Once the walk is over, each gap is the space from the end of one kept block to the start of the next. Time is O(N log N) for N blocks, and space is O(N).

## Walkthrough

Take blocks 1 to 4, 6 to 8, 2 to 3 and 7 to 9. Sorted, they are 1 to 4, 2 to 3, 6 to 8, 7 to 9. The first kept block is 1 to 4. Block 2 to 3 folds into it and keeps the end 4. Block 6 to 8 starts after 4, so it opens a new kept block. Block 7 to 9 folds into it, which makes 6 to 9. The one gap is from 4 to 6.
