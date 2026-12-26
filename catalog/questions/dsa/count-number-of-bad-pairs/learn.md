## Pattern

Rewrite a rule about two positions so that each position carries one number of its own. Then count equal numbers in one pass.

## Key insight

A pair is good exactly when both positions have the same value minus position. So a count of each key already passed gives a position's good pairs in one look, and every other pair is bad.

## Questions that lead there

1. Show `question`. Take positions 0 and 2. What is the position gap, and what is the value gap?
2. How would you count the bad pairs with no cleverness at all? Show `compare-gaps`, then step through it.
3. How many pairs is that for 100,000 values?
4. Which pairs are easier to describe with one rule, the good ones or the bad ones?
5. Write the rule for a good pair. Can you move everything about `j` to one side and everything about `i` to the other?
6. What one number does each position now carry? Show `take-off-position`, then step through it.
7. Which positions end up with equal keys, and what does that say about their pairs?
8. What could you keep as you walk, so that one look gives a position's good pairs? Show `count-keys`, then step through it.
9. Once you have the number of good pairs, how do you get the bad ones?
10. How large can the answer get, and does it fit in 32 bits?

## Traps

- **Counting a match once.** Ask: "If a position matches two earlier ones, how many good pairs does it make?" Let them run `three-on-one-line`.
- **Adding the position instead of taking it off.** Ask: "When the position goes up by one, how must the value change for a good pair?" Let them run `sign-flip-trap`.
- **Raising the count before reading it.** Ask: "Can a position pair with itself?" Let them run `lone-value`.
- **Dropping the sign of the value gap.** Ask: "If the value falls by one while the position rises by one, are the gaps equal?" Let them run `sign-flip-trap`.
- **A 32-bit answer.** In C++ or Java, ask how many pairs 100,000 positions make. Let them run `all-at-the-limit`.

## Prerequisites

- Lists, and a single pass over them.
- Reading and changing a count in a dictionary or map by its key.
- Moving terms from one side of an equation to the other.
- The number of pairs among n items, `n × (n - 1) / 2`.
