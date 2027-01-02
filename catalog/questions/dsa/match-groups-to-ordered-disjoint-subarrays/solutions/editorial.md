## Try every placement

A group may match `nums` in several places. Whichever one we take, the later groups must fit to its right. So how do we know which match to take?

The simplest way is to try them all. Put the first group at one of its matches. Then ask the same question about the next group, using only the part of `nums` after that piece. If the later groups don't fit, come back and try the next match.

The picture below does this for `groups = [[4], [4, 7], [9]]` and `nums = [4, 7, 4, 4, 7, 1]`. Each line of the tree places one group. Each node says where the next group may begin. Watch what happens when `[4]` is moved to the right.

<figure data-figure="placements"></figure>

Every placement is tried, so the answer is right. But look at the two branches that put `[4, 7]` at index 3. They ask the same question about `[9]`, and both fail.

With many groups, these repeats multiply. Each start in `nums` is either used or not, so there can be up to about 2ⁿ ways to place the groups. Each tried start compares at most `m` values, the length of the longest group. That is O(2ⁿ · m) time. The calls in progress take O(G) space for `G` groups.

## Place each group at its earliest fit

In the tree, moving `[4]` to the right never helped. It left fewer places for the groups after it, and no new ones.

That is true for any group. Its first match ends before every later match does. So whatever fits after a later match also fits after the first one. We can take the first match and never come back.

Taking the best-looking choice now, and never undoing it, is called a greedy approach. Here it becomes one scan from left to right. Keep `pos`, the index where the current group may begin. Try each start from `pos` on, comparing value by value. On a full match, move `pos` just past the piece and go to the next group.

The picture below runs it on the same example. Watch the crossed-out indexes: no later piece ever needs them.

<figure data-figure="walk"></figure>

The tree placed groups five times. The scan places only two before it learns that `[9]` has no place.

### Why it's correct

Suppose some valid placement exists. Move its first group left, to that group's first match. The piece now ends no later than before, so the other groups still fit. Do the same for the second group, then the third. We end with exactly the placement the scan builds, so the scan finds one whenever one exists.

### Two near misses

After a match, the next search must begin past the **end** of the piece. Moving on by one index lets two pieces share a value. The picture below makes that slip on `groups = [[1, 2], [2, 3]]` and `nums = [1, 2, 3]`.

<figure data-figure="overlap"></figure>

After a partial match, move the start by one index only. With the group `[5, 5, 8]` and `nums = [5, 5, 5, 8]`, the try at index 0 differs at index 2. Jumping straight to index 2 misses the match at index 1.

### Cost

`pos` never moves back, so each index of `nums` is tried as a start at most once. A try compares at most `m` values. That is O(n · m) time, at most about 250,000 comparisons here, because a group of length `m` has only `n - m + 1` starts. We store a few numbers, so it is O(1) space.
