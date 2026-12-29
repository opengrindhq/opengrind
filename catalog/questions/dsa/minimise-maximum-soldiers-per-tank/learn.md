## Pattern

Binary search on the answer: guess the largest ratio allowed, count the tanks it needs, and halve the range of guesses.

## Key insight

Sharing out the tanks is hard, but checking a target ratio is easy. A battalion of `s` soldiers needs `ceil(s / mid)` tanks to stay at or below `mid`, and the battalions don't affect each other. A higher target never needs more tanks, so one check rules out every target on one side.

## Questions that lead there

1. Show `question`. If every battalion had one tank, which one would decide the answer?
2. Where would you send the first spare tank? And the next? Show `most-soldiers`, then step through it.
3. The biggest battalion got every spare tank. Which ratio never came down?
4. So what should decide who gets the next tank? Show `largest-ratio`, then step through it.
5. Why can no other battalion make better use of that tank?
6. How much work is that for 1,000 battalions and 10,000 tanks? What if there were a billion tanks?
7. Turn it round. If no ratio may be above 9, how many tanks does a battalion of 24 need? Show `one-guess`, one group at a time.
8. As the target goes up, can the number of tanks needed ever go up?
9. So what does one try tell you about all the higher targets, or all the lower ones? Show `close-in`, then step through it.
10. The answer can be a fraction. When is it safe to stop?

## Traps

- **Feeding the biggest battalion.** Ask: "It has two tanks now. Is its ratio still the largest?" Let them run `soldiers-first-trap`.
- **Rounding the tank count down.** The soldiers left over still need a tank. Let them run `example-1`: rounding down gives 2.5, but the answer is 4.
- **Dividing all the soldiers by all the tanks.** Tanks can't be shared between battalions, so that is only a lower limit. Let them run `two-equal`: 12 soldiers over 5 tanks is 2.4, but the answer is 3.
- **Trying only whole-number targets.** Let them run `falling-five`: whole numbers stop at 2, but 1.8 can be done.
- **Stopping too early.** Ask how wide the range is after six rounds. Let them run `example-4`.

## Prerequisites

- Division and rounding up with decimal numbers.
- Binary search on a sorted list.
