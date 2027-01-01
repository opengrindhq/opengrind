## Pattern

Rolling hash: give each string a number, and look up every window's number in a set of allowed ones.

## Key insight

Undoing a swap is the same swap again. So swap letters in `u` once, not in every window. Each swapped version's number comes from three pieces of `u`, without writing the version out.

## Questions that lead there

1. Show `question`. Which windows of `s` match, and why?
2. Lay `u` beside one window and find the first letter that differs. Where could a helpful swap be? Show `every-window`, then step through it.
3. At start 3 the first pair can be repaired. Why doesn't the window count?
4. How many letters does this read for 200,000 `a`s, when `u` is 99,999 `a`s and then a `b`?
5. What if the swap is done in `u`, not in the window? How many different strings can a window equal?
6. Why is it too slow to write all those strings out?
7. Take the prefixes of 4173: 4, 41, 417 and 4173. How do you get 17 from them with one subtraction?
8. Which pieces of 4173 give you 4713? Show `swapped-versions`, then step through it.
9. How do you get each window's number, and what do you do with it? Show `check-windows`, then step through it.
10. Two different strings could share a number. What does keeping two numbers do about that?

## Traps

- **Stopping at the repaired pair.** The letters after the pair must agree too. Let them run `example-4`, where the window at start 3 fails on its last letter.
- **Leaving u out of the set.** With one letter there is no pair to swap, so the set would be empty. Let them run `single-letter`.
- **Allowing any two letters to swap.** Ask which letters may trade places. Let them run `far-swap-trap`.
- **Missing the last window.** It starts at `n - m`. Let them run `whole-string`, where it is the only one.
- **Writing every swapped version out.** Ask how many letters that is when u has 100,000. Let them run `large-all-a`.

## Prerequisites

- Prefix sums, or any way of getting a range from two stored values.
- Remainders, and how they behave under adding and multiplying.
- Sets with constant-time lookup on average.
