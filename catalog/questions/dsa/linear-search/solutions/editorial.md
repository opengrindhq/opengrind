## Scan from the front

The target could be anywhere, or nowhere. The list is in no promised order, so the numbers we have read tell us nothing about the ones we haven't. There is no position we can skip.

So we read the numbers one at a time. That leaves two choices: where to start, and when to stop.

**Start at the front.** The question asks for the first match. If we go from position 0 upward, the first match we meet is the first one in the list.

**Stop at that match.** A later match can't come first, so there is nothing more to learn.

Before we read anything, every position is a possible answer, and so is -1. Each number that isn't the target rules out exactly one answer: its own position. The picture below searches for 9 in the fourth example, where 9 appears twice. Watch the lower row, which holds the answers still possible.

<figure data-figure="first-match"></figure>

The second 9 is never read. Going through a list in order like this is called a linear scan, or linear search.

### When the target isn't there

One miss is not enough to return -1. The target may still be further along. We only know it is missing when every position has been ruled out.

The picture below searches for 5 in the third example. Watch how long -1 has to wait.

<figure data-figure="no-match"></figure>

So `return -1` goes after the loop, never inside it. An empty list needs no special case: the loop has nothing to read, and -1 is returned at once.

### Why it's correct

When we return a position, it holds the target, and every position before it was read and missed. So it is the first match. When we return -1, every position was read and none held the target.

Two near-misses break this:

- Saving each match and carrying on returns the last one. On `nums = [4, 2, 4]` with target 4, it gives 2, but the answer is 0.
- Returning the length when nothing matches gives 3 on `nums = [1, 2, 3]` with target 9. The answer is -1.

### Cost

Each number is compared at most once. In the worst case the target is last or missing, and we read all `n` numbers, so this is O(n) time. We store only the current position, so it is O(1) space.

No method can do better in the worst case. If we skipped a number, it could be the only match.
