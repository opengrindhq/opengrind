## Swap each letter into place

We want small letters at the front, but a letter can't always get there. Two letters of the same colour can never swap, so neither ever passes the other.

A tempting start is to make every swap that puts a smaller letter first, until none is left. The picture below tries it on `cab`, where `a` and `c` are coloured `B` and `b` is coloured `W`.

<figure data-figure="helpful-swaps"></figure>

It stops at `cab`, but `bca` is reachable. The string had to become `cba` on the way, which is worse. So judge the place a letter can end up in, not each swap.

Which letters can reach place 0? The first letter of the string is already there. A letter of the other colour can get there if every letter in front of it can be passed. That is true only for the first one of its colour. So each place has at most two candidates: the first `B` letter left and the first `W` letter left.

Fill the places from the left. Find the two candidates, pick the smaller, and swap it back to its place. The picture below does this on the fourth example. Watch the crosses: those letters are stuck behind one of their own colour.

<figure data-figure="into-place"></figure>

Each place gets the smallest letter that can reach it. An earlier place always matters more than a later one, so the string is the smallest possible.

### Cost

Finding a candidate and swapping it back can each walk over the whole rest of the string. With one colour only, every search runs to the end: about 5 billion steps for 100,000 letters. That is O(n²) time. The letters and their colours are kept in two lists, so it takes O(n) space.

## Merge the two colours

The swaps never change the order inside a colour. So we don't need to make them. Keep the `B` letters in one list and the `W` letters in another, each in its original order. The two candidates are always the two front letters.

Take the smaller front letter, move that list's marker forward, and repeat. When one list runs out, take the rest of the other. The picture below builds the same answer as before.

<figure data-figure="two-lists"></figure>

This is the merge step of merge sort, with one difference: the lists don't have to be sorted. In the picture, `a` is the smallest letter, but it has to wait for `c`.

### Why it's correct

Any way of mixing the two lists can be reached. The letter we want next has only letters of the other colour in front of it, so it can swap past them all. And nothing else can be reached, because each colour keeps its order.

The two front letters are never equal. A letter has one colour, so it can't be in both lists. That means the smaller front is always a clear choice, and the other front loses nothing by waiting.

Sorting the whole string ignores the order inside a colour. On `s = "ba"` with both letters coloured `B`, it returns `ab`, but the string can't change at all.

### Cost

Splitting reads each letter once, and each step of the loop places one letter. That is O(n) time. The two lists and the answer hold every letter, so it takes O(n) space.
