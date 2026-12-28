## Three running counts

When a smaller number comes after a larger one, one of the two has to go. The hard part is knowing which, because the right choice depends on numbers we haven't read yet.

Turn the question around. Deleting the fewest is the same as keeping the most. So we want the longest list we can keep that never goes down.

The simplest way is to try every choice. Each number stays or goes, so `n` numbers have 2ⁿ possible lists. For 100 numbers that would never finish.

### What to remember

Read the numbers from the left. It is tempting to remember only the longest list kept so far. The picture below shows why that fails on `1, 3, 2, 2, 3, 3, 1`.

<figure data-figure="which-to-extend"></figure>

After two numbers, `1, 3` is the longest list. But it ends in a 3, so no 2 can ever join it. The shorter list `1` can take both 2s, and it wins.

What a list can take next depends only on its last number. **So for each last number, remember only the longest list.** Of two lists that both end in 2, the longer one is never worse, because both can take the same numbers later.

There are three possible last numbers, so we keep three lengths: `ones`, `twos` and `threes`.

### Add one number at a time

Each new number joins the longest list it is allowed to follow:

- A 1 can follow only a list that ends in 1.
- A 2 can follow a list that ends in 1 or 2.
- A 3 can follow any list.

The code calls that list's length `before`. The new length is `before + 1`, and only one of the three lengths changes.

The picture below walks the whole list. Watch the first 2, at position 2. The longest list can't take it, but the list that ends in 1 is still there.

<figure data-figure="three-lengths"></figure>

The answer is the length of `nums` minus the largest of the three lengths. Take the largest, not the one changed last. Here the last number is a 1, and its list has only 2 numbers.

Building the best answer for a longer part from the answers for a shorter part is called dynamic programming. The list we keep is known as the longest non-decreasing subsequence.

### Why nothing is missed

Take any list that ends at the number just read. Remove that number, and what is left is empty or ends in a value the number may follow. We already hold the longest list for each such value. So adding one to the largest of them gives the longest list ending here.

The usual slip is to give each number only its own row. The picture below lets a 2 count only earlier 2s, on `1, 1, 2, 3`.

<figure data-figure="lost-ones"></figure>

That list is already in order, yet this version deletes a number. The 2 should have joined the two 1s.

### Cost

Each number takes constant work, so this is O(n) time. Three lengths are stored, however long the list is, so it is O(1) space.
