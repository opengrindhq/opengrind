## Pattern

Simulation: make the rows one at a time, each from its own length.

## Key insight

Row `i` has `i` digits, and only its two ends differ from the rest. So fill the row with 2s, then write a 1 at position 0 and at position `i - 1`. In row 1 those are the same position, so the second write changes nothing and no special case is needed.

## Questions that lead there

1. How many digits does row 3 have, and which of them are 1? Show `question`.
2. You could go digit by digit. What two questions would you ask at each one?
3. Do you need to ask them everywhere, or do you already know where the answer is yes?
4. If a row starts as all 2s, which positions are wrong? Let them answer, then show `fill-then-ends` and stop before the second write in row 1.
5. What will the second write do in row 1? Let them say, then take that step. What is left between the ends in row 2? Step through the rest.
6. How many 2s does row 5 keep? Let them say, then step through `longer-rows`.
7. Does this write fewer digits than asking at every digit? How many digits does the whole answer hold?
8. What if we keep one string of 50 twos and cut every middle from it? Which row fails first? Let them work it out, then show `short-buffer`.

## Traps

- **Giving row 1 two digits.** Joining a 1, the middle and a 1 always writes two ends, but row 1 has room for one digit. Let them run `single-row`.
- **Leaving 2s at the ends.** The fill alone is not enough. Let them run `two-rows`, where every digit is an end.
- **One 2 too many in the middle.** The middle has `i - 2` digits, not `i - 1`. Let them run `three-rows` and count the digits of row 3.
- **Cutting the middle from a stored string of 50 twos.** Row 53 needs 51 of them. The test `fifty-rows` still passes, so let them run `hundred-rows`.

## Prerequisites

- Loops and building strings.
- Positions counted from 0, so the last of `i` digits is at `i - 1`.
