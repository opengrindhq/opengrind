## The most common letter sets the limit

Count how often each letter appears. A letter with copies to place can use at most every other place, so it fits only if its count is no more than half the length, rounded up. If the most common letter has more copies than that, no arrangement works, and the answer is the empty string. The check takes O(n) time.

## Fill every other place first

When the check passes, lay the letters out in one long list, grouped by letter, with the most common letter's group first. Then write that list into the even places (0, 2, 4, ...), and when those run out, into the odd places (1, 3, 5, ...).

The most common letter starts at place 0 and fills the even places it needs, and it never reaches the odd places. Any other letter has fewer copies, so even if its group spills from the even places into the odd ones, it cannot end up in two places that touch. The whole method runs in O(n) time with O(n) space for the output.

Walk through `s = "aaabc"`. The counts are a 3, b 1, c 1. The most common letter has 3 copies, and the limit for 5 places is 3, so it fits. The list is a, a, a, b, c. The even places 0, 2, 4 take the three a's, then place 1 takes b and place 3 takes c. The result is `abaca`, with no two equal letters side by side.
