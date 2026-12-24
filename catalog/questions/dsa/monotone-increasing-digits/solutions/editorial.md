## Count down from n

One digit in the wrong place spoils a number, and the nearest good number below may look quite different. For `13324` the answer is `12999`: four of the five digits change.

The simplest way is to try the numbers in order. Start at `n` and check whether any digit is smaller than the one before it. If so, subtract one and check again. The first number that passes is the largest, because every number above it has failed.

The picture below runs this on `110`. Watch the orange digits. From `109` down to `100`, they are the same two every time.

<figure data-figure="count-down"></figure>

The gap to the answer can be large. For `n = 999,999,998` the answer is `899,999,999`, almost 100 million numbers below. The gap can reach about a tenth of `n`, and checking a number reads its digits. That is O(n log n) time. The digits of one number take O(log n) space.

Most of those steps change digits after the drop, which can't repair it. We should change the drop itself.

## Repair the digits once

Take any number smaller than `n`. It keeps some of the front digits of `n`, then goes lower at one position. After that, its digits are free.

So for each position there is one best choice: keep the digits before it, lower this digit by one, and fill the rest with 9s. If that number still drops, so does every other number that first goes lower there. A 9 never causes a drop, so the drop is in the front part, and going even lower doesn't help.

A longer kept front gives a larger number. So we want the rightmost position whose choice has no drop.

We can find it without building the choices. Walk from the left to the first drop, and lower the digit before it by one. If the digit before that one is now larger, there is a new drop. Step back and lower that digit too. When the drops are gone, fill everything after the leftmost lowered digit with 9s.

The picture below runs this on `13324`. The grid holds the five choices, one row for each position. Watch the rows go from the bottom up.

<figure data-figure="repair"></figure>

Row 2 shows why the step back matters. It lowers only the digit before the drop, and gives `13299`, which still drops from 3 to 2. A new drop opens only when the two digits were equal, so the step back walks over a run of equal digits.

### When the front digit reaches 0

The step back may reach the front, and a 1 there becomes 0. The picture below shows this on `1000`.

<figure data-figure="front-zero"></figure>

Turning the digits back into a number removes the 0. If the first walk finds no drop, nothing changes and `n` is the answer. A 0 is never lowered, because we only lower a digit that is larger than the one after it.

### Why this is the largest

The first drop rules out `n` and every choice at the drop or to its right. They all keep the larger digit in front of a smaller one. Each step back rules out one more choice, for the same reason. We stop at the first choice that works, and the choices further left are smaller. Making the best local repair and never undoing it is called a greedy method.

A near miss keeps the digit before the drop and only fills with 9s. On `21` that gives `29`, which is above `n`. The answer is `19`.

### Cost

Each walk passes over the digits at most once. A number `n` has about log n digits, at most ten here. So it is O(log n) time, and O(log n) space for the digits.
