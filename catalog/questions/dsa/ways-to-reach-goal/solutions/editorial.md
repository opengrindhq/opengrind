## Collect every move list

Trying every way to delete letters is easy. The hard part is that two ways can leave the same list. In `rrlr`, the list `r` can be picked from three places, and it must count once.

The simplest way is to write down every list and let a set drop the repeats. Keep one set for each spot on the line, holding the lists that end there. At first there is only the empty list, on `start`.

Now read `path` one letter at a time. Put the letter on the end of every list so far. The longer list ends one spot to the side, and one that steps off the line is dropped. The old lists stay too, because we may delete this letter.

The picture below runs this on the fourth example. Watch the orange lists: they were made before, so the set already holds them.

<figure data-figure="collect"></figure>

The answer is the size of the set on `goal`. It is correct, because every choice to keep or delete a letter is followed. A dropped list never comes back, since a walk that has left the line is already ruined.

But the sets can almost double with each letter, and `path` can have 1,000. Each list also takes up to `n` letters to copy. So this is O(2^n · n) time and space. We need the size of each set without the lists in it.

## Shift the counts and drop repeats

Where a list goes next depends only on the spot it ends on. So we can keep one count for each spot, and move whole counts instead of lists. Reading `r` moves every count one spot right.

That alone counts repeats twice, so we need to know how many there are. Look at the last step of the picture above again. The orange lists are exactly the row that the `r` before it made.

That is no accident. The blue lists were there when that `r` was read, and lists are never removed. So they are here now, and adding `r` makes the same lists again.

So for each letter, save the counts from just before it was read. When it comes back, move those saved counts one spot too. They are the repeats: take them away, and only new lists are left.

The picture below is the same run with only the counts. The blue row holds the saved counts, and the orange row is where they move.

<figure data-figure="counts"></figure>

Building each row of counts from an earlier one like this is called dynamic programming.

### Why the repeats are exactly those

Take any list we already have that ends in `r`. Remove that last `r`. What is left was there before the most recent `r` was read, because the last letter came from that `r` or an earlier one. So it is among the saved lists, and we take it away once. A list that wasn't saved makes something new.

The near-miss is to skip the subtraction and count every choice. On `path = "rr"` with `goal = 1`, both letters make the list `r`, so that returns 2. The answer is 1.

The save must happen every time the letter is read, not only the first time. In `rrlr`, saving only at the first `r` leaves `rr` counted twice on spot 2.

The other slip is taking away the counts from after the earlier read. Those include lists that did not exist when the letter was read, so too much is removed. On `rr` with `goal = 2`, the list `rr` would vanish.

### Cost

Each letter moves two rows of `limit + 1` counts and combines them. That is O(n · limit) time, a few million steps at the largest sizes. We keep a few rows at once: the current counts and one saved row for each letter. So it is O(limit) space.

Take every count modulo `1000000007`. A subtraction can then go below zero, so in C++, Java and JavaScript add the modulus before taking the remainder.
