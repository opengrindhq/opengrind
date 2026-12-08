## Try every swap

Any swap picks two digit positions. A number with `d` digits has `d × (d − 1) / 2` such pairs, so nine digits give 36. Make each swap, read the result back as a number, and keep the biggest. The number itself counts too, so a swap that makes it smaller is never taken. This is correct and fast at this size: O(d²) time, O(d) space, with `d` at most 9.

## Last occurrence of each digit

Only the first position that can improve matters. Take `1993`. The digits are `1, 9, 9, 3`. The first digit, 1, has bigger digits after it, so the swap happens there. Use the biggest digit after it, which is 9. Two 9s sit at positions 1 and 2. Take the last one: swapping with position 2 gives `9913`. Swapping with position 1 gives `9193`, which is smaller. The 1 that moves away from the front lands further right, where it costs less.

Why the first position: if a digit has no bigger digit after it, no swap can help there. So every digit before the first improvable one is at least as big as everything after it. Nothing earlier can improve, and the first improvable spot is the only one worth changing.

The steps are:

1. Record the last index of each digit 0 to 9.
2. Walk from the left. At each position, try the digits above the current one, from 9 down. The first one whose last index lies after this position is the swap.
3. Make that swap and return.

Each position checks at most nine digits, so the time is O(d), and the space is ten slots, O(1).
