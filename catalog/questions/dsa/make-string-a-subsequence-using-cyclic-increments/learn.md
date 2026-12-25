## Pattern

Two pointers moving the same way: one position in each string, and the one in `str2` moves only on a match.

## Key insight

A letter of `str1` has two versions, as it is or bumped, so decide only when you reach it. Match each letter of `str2` at its first chance. A later match leaves less of `str1` for the rest, never more.

## Questions that lead there

1. Show `question`. Which letters would you bump, and what does `str1` become?
2. How could you be sure without any trick? How many groups of letters are there to bump, and what does one more letter do to that number?
3. Take one letter of `str1`. How many different letters can it end up as?
4. You read `str1` from the left. What must you remember to know whether to bump the letter you are on? Show `walk`, then step through it.
5. What does the `z` become, and why?
6. Two letters of `str1` can match the same letter of `str2`. Would you take the first or wait? Show `wait-or-take`, then step through it.
7. Which letters are left after the earlier match, and which after the later one? Can waiting ever help?
8. When `str1` ends, how do you know the answer? Show `walk-fails`, then step through it.
9. What happens if you compare only the letter as it is? Show `no-bump`, then step through it.

## Traps

- **Forgetting the bump.** Ask how many versions each letter has. Let them run `bump-needed`.
- **Forgetting the wrap.** Ask what a bumped z becomes. Let them run `wrap-around-letter`.
- **Bumping backwards.** Ask: "Can a bump turn c into b?" Let them run `backward-step`.
- **Ignoring the order.** Ask whether the letters of str2 can be matched in any order. Let them run `order-trap`.
- **Waiting for a letter that needs no bump.** Ask what waiting leaves for the next letter. Let them run `each-letter-once`.
- **Reading past the end of str2.** Ask which letter is needed once all of str2 is matched. Let them run `skip-gaps` in Python or Java, which stop with an error there.

## Prerequisites

- Strings, and reading a letter by its position.
- What a subsequence is.
- Turning a letter into a number and back, to find the letter after it.
