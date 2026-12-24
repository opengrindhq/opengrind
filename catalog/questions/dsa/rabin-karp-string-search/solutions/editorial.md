## Compare each window

The pattern may start at any position, and a start can look right for many letters before one differs.

The simplest way is to try every start. The run of text the pattern would cover there is called a window. Compare it with the pattern letter by letter, and stop at the first difference.

The picture below runs this on `text = aabaaab`, `pattern = aab`. Each row is one start.

<figure data-figure="every-window"></figure>

It is correct, because no start is skipped. It took 12 letter comparisons for a text of 7 letters, since neighbouring windows share letters and each start reads them again.

Call the text's length `n` and the pattern's `m`. A text of 50,000 `a`s with a pattern of 24,999 `a`s and a final `b` needs over 600 million comparisons. The time is O(n × m), and the extra space is O(1).

## Rolling hash with a check

Comparing two numbers is one step, however long the strings are. So give each window a number, and look at its letters only when that number equals the pattern's.

### From letters to a number

Read a string as we read a decimal number, but with base 256 in place of 10. Each letter's character code is one digit.

<figure data-figure="one-number"></figure>

A number made from a string like this is called a hash.

### From one window to the next

Building each window's number from scratch would read all `m` letters again. Decimal digits show a way out. To go from `1234` to `2345`, take out the 1 in front, which leaves 234. Then multiply by 10 and add 5.

That is the insight: when the window moves one place, one letter leaves and one arrives, so its number can be updated instead of rebuilt.

The first letter was multiplied by 256 once for each letter after it. So it is worth its code × 256 to the power `m - 1`. The code works out that power once, as `top`.

Watch the numbers in the picture below. Each step checks one window, then takes out the orange letter and brings in the purple one.

<figure data-figure="slide-number"></figure>

Three of the five windows are ruled out by number alone. Letters are compared only at the two matches. A hash that is updated along the text is a rolling hash, and this search is called Rabin-Karp.

### Keep the numbers small

The number of a long pattern would have thousands of digits. So after every step, keep only the remainder after dividing by a large prime, `1,000,000,007`. The updates still work on remainders. In the example above the numbers are too small for this to change them.

In C++, Java and JavaScript, a subtraction can go below zero and `%` then keeps the minus sign. Add `mod` before taking the remainder.

### Why nothing is missed

Equal strings always get equal numbers. So a window with a different number can't be a match, and skipping it is safe.

The other direction fails. Many strings share a remainder, which is called a collision. The picture below shows a version with the modulus 101 that never compares letters. Both `aK` and `bz` leave 61.

<figure data-figure="same-number"></figure>

A large modulus makes this rare, not impossible: `arpyaj` and `qredrr` collide even with `1,000,000,007`. So when the numbers agree, compare the letters before recording the start.

Check the last window too. It starts at `n - m`, and in `xxxab` with the pattern `ab` it is the only match.

### Cost

Making the first two numbers takes O(m) steps, and each slide takes a constant number. So the numbers cost O(n + m) in total.

Each window whose number agrees costs up to `m` more letter comparisons. When matches and collisions are few, the total stays near O(n + m). When almost every window matches, as in a text of only `a`s, it can grow to O(n × m). Only a few numbers are kept, so the extra space is O(1).
