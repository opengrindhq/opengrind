## Pattern

Rewrite a pair condition so each element carries one number. Then the pairs that satisfy it are the pairs with matching numbers, and matches can be counted in one pass.

## Key insight

`j - i = nums[j] - nums[i]` is the same as `nums[j] - j = nums[i] - i`. A good pair is a pair with equal keys. Count the good pairs, then subtract them from all the pairs.

## Questions that lead there

1. Write the condition for a pair to be good. Which numbers are in it?
2. Move the position terms to one side. What is left on each side?
3. What can you say about two elements that give the same result from question 2?
4. A value that appears k times with the same key forms how many good pairs?
5. As you scan once, how can you count the earlier matches for the current element?
6. How do you turn the count of good pairs into the count of bad pairs?

## Traps

- **Counting a match once.** Ask: "If an element matches three earlier ones, how many good pairs is that?" Let them run `three-on-one-line`.
- **Adding the position instead of subtracting it.** Ask whether the position should move the value the same way on both sides. Let them run `sign-flip-trap`.
- **Off by one on the total pairs.** Ask how many pairs one element makes. Let them run `lone-value`.

## Prerequisites

- Hash maps, and counting how often a key has appeared.
- Rewriting an inequality or equality so one side depends on one index only.
- The formula for the number of pairs in n items.
