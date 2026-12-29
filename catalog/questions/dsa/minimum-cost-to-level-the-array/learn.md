## Pattern

Greedy pairing with a cap, then a search over a few candidate levels. The cost runs in a straight line up to one turning point, so only the levels around its ends need pricing.

## Key insight

At a fixed level, the lowest value's raises can pair only with the raises of the others. So the number of pairs is the smaller of half of all the raises and what the others need together. Once the others need as much as the lowest value, going two levels higher only adds pairs.

## Questions that lead there

1. Show `question`. If all the values stop at 4, what moves do you need, and what do they cost?
2. Could it be cheaper to go past 4? Why would anyone make more raises than they have to?
3. Fix a level. How many raises are needed in all? Does the choice of moves change that number?
4. When is one paired move better than two single ones?
5. Show `line-up` at its start, then step to the first level. Why does nothing pair here?
6. Step on. Whose raises are left without a partner, and what decides how many?
7. At which level does everyone find a partner? What has become equal there?
8. So how many pairs fit at any level? Say it as the smaller of two numbers.
9. What if you pair half of all the raises and leave out the second number? Show `self-pairs`, then step through it.
10. Go up one level, and say the lowest value still needs at least as much as the others together. How many pairs do you gain, and how many singles do you lose? Is it the same at every such level?
11. Show `level-costs`, then step through it. Where can the lowest dot of a straight line be?
12. After the shaded stretch, what do two more levels add? What do they save?
13. Which levels do you have to price, then? How do you compute where the stretch ends?

## Traps

- **Pairing half of all the raises.** Ask: "Whose raises are in this pair?" Let them run `trap-pairs-allowed`, where it returns 2 instead of 8.
- **Stopping at the largest value.** Ask what the others could offer the lowest value one level higher. Let them run `one-far-below`, where it returns 9990 instead of 1998.
- **Jumping straight to the level where the others catch up.** The line can rise as well as fall. Let them run `four-with-one`, where leaving out the largest value returns 29 instead of 15.
- **Always pairing.** Ask what two single moves cost. Let them run `example-3`, where pairs give 34 instead of 28.
- **A 32-bit total.** Ask how large the number of values times the level gets. Let them run `rising-by-ten`.
- **Comparing costs after the modulo.** Ask which of two costs is smaller once both have wrapped around. Let them run `one-low-rest-high`.

## Prerequisites

- Finding the smallest, the largest and the sum of a list in one pass.
- Rounding a division up.
- Saying why a greedy choice is safe, at least informally.
