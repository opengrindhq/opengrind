## Pattern

Walk from the right and keep the values already passed in order. Each step is then one lookup: the smallest passed value above this one.

## Key insight

When you walk from the right, the values already passed are exactly the ones after the current value. Kept in sorted order, they split at one place, and the value standing there is the smallest greater one.

## Questions that lead there

1. Show `question`. Why is the result for the first 4 not 9, and not 4?
2. How would you find the results with no cleverness? Show `every-pair`, then step through it.
3. In the first row, the result changed from 9 to 6. Why couldn't we stop at 9?
4. How many pairs is that for 10,000 values? Which values are read again and again?
5. From which end could you walk so that the values after the current one are already known?
6. If you kept those values in order, where would the greater ones be? Which of them do you want?
7. Show `keep-in-order`, then step through it. At the 9, why does the result stay -1?
8. At the last step, two values come before the place. Why is the equal 4 one of them?
9. Where does the current value go, and do you have to search again for that?
10. How long does the lookup take? How long does the insert take in a plain list, and in a sorted set?

## Traps

- **Counting an equal value as greater.** Ask: "Can a value be the answer for an equal copy of itself?" Let them run `duplicates-small`.
- **Stopping at the first greater value.** Ask whether a smaller answer could stand further right. Let them run `wide-gaps`.
- **Comparing with a starting best of -1.** Ask: "Is any value here smaller than -1?" Without a check for "nothing found yet", every result stays -1. Let them run `increasing`.
- **Walking from the left.** Then the passed values are the ones before the position, not after it. Let them run `decreasing`.

## Prerequisites

- Binary search over a sorted list.
- What a sorted set offers: add a value, and find the next one above a given value.
