## Pattern

Group by key, keep the best of each group, then take the top few. Here the key is the x-value, a hash map holds one y for each, and we add the top three.

## Key insight

Two picks can't share an x-value, so each x-value needs only its largest y. Once each x has one y, any three of them are allowed.

## Questions that lead there

1. Show `question`. Which three positions would you pick, and why not simply the three largest y-values?
2. How would you find the best sum with no cleverness at all? Show `every-triple`, then step through it.
3. Some crossed-out sums are larger than the answer. What is wrong with them?
4. How does the number of choices grow as the list gets longer?
5. Say x = 4 appears with y = 3 and with y = 5. When would you ever pick the 3?
6. So what is worth remembering for each x-value? Show `one-per-x`, then step through it.
7. Now each x has one y. Which three of them may you pick together?
8. So which three do you want? Show `pick-three`, then step through it.
9. What if fewer than three x-values are left to pick from?

## Traps

- **Adding the three largest y-values of the whole list.** Ask which x-values they have. Let them run `top-three-y-trap`.
- **Keeping the first y seen for an x.** Ask what happens when a larger one comes later. Let them run `best-inside-dupes`.
- **Treating a new x as if it had y = 0.** A negative y then never gets in. Let them run `example-3`.
- **Starting the best sum at -1 when trying every choice.** Ask what happens when every sum is below -1. Let them run `min-triple-negative`.

## Prerequisites

- Arrays and a single pass over them.
- A hash map: storing a value under a key and looking it up.
- Sorting a list from largest to smallest.
