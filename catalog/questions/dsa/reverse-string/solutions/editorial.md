## Move each character to the front

Reading a list backwards is easy. The hard part is changing the list itself: a character can only move into a place that another one already holds.

Moving one character at a time avoids that clash. Take the character at place 1 out and put it in front. Do the same with place 2, then place 3, up to the last. Each one lands in front of all that came before it, which is the reversed order.

Watch the grid of writes in the picture below. The blue cells show what each move costs.

<figure data-figure="move-to-front"></figure>

It is correct, and it needs no second list, so the space is O(1). But making room at the front shifts every character before it. For `n` characters that is about n²/2 shifts, so the time is O(n²). For 100,000 characters it is about 5 billion.

## Reverse into a second list, then copy back

We already know where each character ends up: the first goes last, the second goes second to last, and so on. So each place could be written just once.

The catch is that a write wipes out what was there. A second list solves it. Build the reversed list first, then copy it back over `s`.

In the picture below, watch the orange character at each step. For the first few places, the second list holds its only copy.

<figure data-figure="write-back"></figure>

The copying back is not optional. In Python, `s = s[::-1]` builds the reversed list and gives it the name `s` inside the function. The caller's list never changes. On `["m", "n"]`, the caller still sees `m, n`.

Each character is copied twice, so the time is O(n). The second list is as long as `s`, so the space is O(n). The question allows only O(1).

## Swap from both ends

Look again at the first write. The last character goes to place 0 and wipes out the first one. Where does that first character belong? At the end, in the place the last one just left.

So the two need each other's places. Swap them, and both are finished with nothing lost. Then the second and the second to last do the same.

Put `left` on the first place and `right` on the last. Swap their characters, then move both one place inward. Stop when they meet or cross. Moving two positions toward each other like this is called two pointers.

The picture below runs it on the same list. Watch the white part between the green ends shrink by two at every step. Then compare the grid with the first one.

<figure data-figure="swap-ends"></figure>

### Why it is correct

`left` and `right` are always equally far from their own ends. So the character at `left` belongs at `right`, and the other way round. Everything outside them is finished and never touched again. With an odd length, the two meet on the middle character, which is already in place.

### Where to stop

With an even length there is no middle character. After the last swap, `left` and `right` have crossed. One more swap would take the middle pair a second time and undo it.

The picture below shows that mistake on `a, b, c, d`. The loop makes `n // 2 + 1` swaps, one too many.

<figure data-figure="one-too-far"></figure>

The condition `left < right` stops in time for both kinds of length.

### Cost

There are `n // 2` swaps, and each takes constant work. The time is O(n). Only two positions and the two characters being swapped are stored, so the space is O(1).
