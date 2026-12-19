## Rescan for a free letter

Nobody tells you the alphabet. The words only hint at it, and each hint is hidden inside two words.

Look at two neighbouring words, such as `ca` and `cd`. They start the same, then differ at `a` and `d`. Since `ca` comes first, `a` must come before `d`. That is all the pair says: the order of the two words was settled there, so the letters after it say nothing.

Draw each such fact as an arrow, from the letter that comes first. Only neighbours need comparing. A word further down comes after both, so any fact it gives already follows from the arrows in between.

When one word is the start of the other, they never differ, and the shorter word must come first. If it comes second, as in `["ab", "a"]`, no alphabet can fix that, so the answer is an empty string.

The picture below reads the arrows off the fourth example, one pair of neighbours at a time. Watch the fifth step: `ab` and `da` give an arrow that is already there, and their second letters are crossed out.

<figure data-figure="facts"></figure>

Now build the order. A letter can go next when no arrow reaches it from a letter not yet placed. So search the letters in alphabet order, place the first free one, and search again.

<figure data-figure="rescan"></figure>

This is correct. Each letter is placed only after every letter with an arrow into it. If a search finds no free letter, each letter left has an arrow in from another letter left. Follow those arrows back and some letter must come round twice: the facts form a loop, and no order works.

But every round starts again at `a` and passes the same letters. There are `k` rounds, and a round can check every arrow for each letter. With E arrows, placing costs about k × k × E checks. Reading the `n` words looks at their `L` letters once, and checks each arrow found against those found before. That is O(L + n·E + k²·E) time and O(k + E) space.

## Queue of free letters

The search keeps asking the same question: does any unplaced letter point at this one? Keep the answer as a count instead.

For each letter, count the arrows coming into it: how many letters must come before it. A count of zero means the letter is free. When you place a letter, cross off the arrows that leave it. Each letter they reach waits on one fewer, and a letter whose count drops to zero becomes free.

The picture below runs this on the same example. Watch `b`: it waits on two letters, so placing `a` lowers it to one, and only placing `d` frees it.

<figure data-figure="take"></figure>

All five letters get placed, so `ecadb` is an answer. The rescan gave `cadbe`, which works too: any order that keeps every arrow is accepted.

Now replace the example's last two words, `da` and `db`, with one word, `ad`. That leaves six words. Then `ad` before `ab` puts `d` before `b`, and `ab` before `ad` says the opposite. The picture below runs the same steps on that list.

<figure data-figure="stuck"></figure>

Three letters get placed, then nothing is free. `b` and `d` wait on each other, so neither count reaches zero. Fewer than `k` letters placed means a loop, and the answer is empty.

This order is called a topological sort, and placing free letters one by one is Kahn's algorithm. People usually keep the free letters in a queue. The code takes the last one in its list, which is just as good: a free letter stays free until it is placed.

### The traps

- The arrow points from the earlier word's letter. Drawn backwards, `["ab", "ac"]` puts `c` before `b`.
- `["abc", "ab"]` gives no arrow at all. Without its own check, the code returns an order instead of an empty string.
- Letters left over mean a loop. Adding them at the end breaks an arrow, as the changed example shows.

### Cost

Reading the words costs the same as before, O(L + n·E). Placing takes each letter and each arrow once, O(k + E). So the time is O(k + L + n·E) and the space O(k + E). Keeping the arrows in a set as well would make the repeat check one step, for O(k + L + E).
