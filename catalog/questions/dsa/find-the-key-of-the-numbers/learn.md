## Pattern

Reading a number digit by digit: divide by the place value, then take the remainder by 10.

## Key insight

Each digit of the key depends on one place only. Dividing a short number by a place bigger than itself leaves 0, so the missing digits look after themselves.

## Questions that lead there

1. Show `question`. Why does 729 have a 0 in front of it here?
2. How would you work out the key by hand? Show `columns`, then step through it.
3. Which of the three numbers does each digit of the key come from?
4. What would change if the extra zero went behind 729? Show `zeros-behind`, then step through it.
5. Now leave the text out. How can you get the 4 out of 5438 with arithmetic? Try dividing by 100 first.
6. What does 729 leave when you divide it by 1000 and drop the remainder? Do we still need to pad?
7. The key so far is 1 and the next digit is 2. What sum turns that into 12?
8. Put those steps together. Show `division`, then step through it.
9. The key starts with a zero. What happens to that zero when the key is a number?

## Traps

- **Putting the zeros behind the number.** Ask what the 7 in 729 is worth, and in which column it must sit. Let them run `same-digits-five`.
- **Returning the smallest of the three numbers.** Ask whether two digits of the key can come from different numbers. Let them run `four-digit-mixed`.
- **Going from the ones place up with the same key step.** The key comes out backwards. Let them run `same-digits-five`.
- **Returning text.** The key is an integer, so 0001 must come back as 1. Let them run `lead-zero-trap`.

## Prerequisites

- Place value: ones, tens, hundreds, thousands.
- Whole-number division and the remainder.
