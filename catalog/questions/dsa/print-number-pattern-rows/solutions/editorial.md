## Fill with 2s, then set the ends

Each row is a simple shape, but its two ends follow a different rule from its middle. The short rows are where that goes wrong. Row 2 has no middle, and in row 1 the two ends are the same digit.

**The long way to write it.** Go through every row one digit at a time and ask two questions. Is this the first digit? Is this the last? One yes means 1, and two noes mean 2. This is correct. For `n = 5` it writes 15 digits and asks up to 30 questions. The rows hold about half of `n * n` digits, so the time is O(n^2).

**The insight.** We already know where the ends are: position 0 and position `i - 1`. So don't ask at every digit. Fill the row with `i` twos, then write a 1 at each of those two positions.

This saves questions, not digits. Both ways write every digit of the answer, so neither is faster for large `n`. The gain is shorter code with no condition in it.

The picture below makes the three rows for `n = 3`. Watch row 1, where both writes land on the same digit.

<figure data-figure="fill-then-ends"></figure>

**Why it is correct.** Every digit of a row is either an end or in the middle. A middle digit gets its 2 from the fill, and nothing touches it again. An end gets its 1 after the fill, so no 2 can cover it. The next picture shows the finished rows, one at a time, up to `n = 5`.

<figure data-figure="longer-rows"></figure>

**The trap: row 1.** It is tempting to join three parts: a 1, then `i - 2` twos, then a 1. Row 1 would then need -1 twos. Python treats that as none and gives `11`, one digit too many. In C++, Java and JavaScript, asking for -1 copies stops the program with an error. The test `single-row` catches it. Filling first avoids the problem, because the second write goes over the first.

**The other trap: a stored string that is too short.** Some code keeps one string of 50 twos and cuts every middle from it. The picture below checks it on `n = 100`, the test `hundred-rows`.

<figure data-figure="short-buffer"></figure>

Every test up to `n = 50` passes, so the mistake is easy to miss. Making each row's 2s from its own length has no such limit.

**Cost.** Row `i` costs `i` writes for the fill and two for the ends. The rows together hold `n * (n + 1) / 2` digits, about half of `n * n`. So the time is O(n^2), and the list we return takes O(n^2) space. For `n = 1000` that is 500,500 digits. The answer itself is that long, so no method can do less.
