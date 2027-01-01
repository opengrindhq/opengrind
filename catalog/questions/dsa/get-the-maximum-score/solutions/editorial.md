## Try both ways at every shared number

A path only has a choice at a shared number. There it can stay on its list or jump to the other one. Which is better depends on numbers it hasn't read yet.

The simplest way is to try both. Follow a path from the front of each list and add up what it reads. At a shared number, work out the best rest on this list and the best rest on the other, then take the larger.

The picture below runs this on the last example, where 8 is the only shared number. Watch the boxes at the bottom.

<figure data-figure="every-jump"></figure>

It is correct, because every path is tried. But each shared number splits the work in two. With `s` shared numbers that is O(2^s × (n + m)) time. The map from each number to its place, and the waiting calls, take O(n + m) space. Fifty shared numbers are already far too many.

The picture also shows the waste. Both starts reach 8, and both then ask for the same two rests. What lies ahead doesn't depend on how the path got there.

## Walk both lists, keep the larger total

Turn that around. At a shared number, every path has the same choices ahead, whichever list it came along. So among all the paths that reach it, only the one with the largest total can matter.

Keep two totals. One is the best path now on `nums1`, the other the best path now on `nums2`. Read the numbers of both lists together, always the smaller of the two next ones.

- A number on one list only is added to that list's total. A path there can't skip it.
- At a shared number, both totals become the larger of the two, plus that number once.

Reading the smaller number first makes both lists reach a shared number at the same step. Moving through two lists this way is called two pointers, and it is the same walk that merges two sorted lists.

The picture below runs it on the first example. Watch the totals at 4 and at 9. The smaller one is crossed out, and the larger one feeds both lists.

<figure data-figure="merge-walk"></figure>

### Why nothing is missed

Between two shared numbers no path can change lists. So each total just adds what its list holds. At a shared number, the dropped total is no larger than the kept one. Any path built on it can be rebuilt on the kept one, with a score at least as high.

A tempting shortcut is to jump at every shared number and never compare. The picture below tries it on the last example. It returns 29, but staying on `nums2` gives 36.

<figure data-figure="always-switch"></figure>

Take the modulo only at the end. A total that has wrapped around looks small, so the next comparison could keep the wrong one. In C++ and Java, hold the totals in 64-bit integers, because they can reach about 10^12.

### Cost

Each step reads one number, or one shared number from both lists. That is at most `n + m` steps, so O(n + m) time. Only two positions and two totals are kept, so it is O(1) space.
