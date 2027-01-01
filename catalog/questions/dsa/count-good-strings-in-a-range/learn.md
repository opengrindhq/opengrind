## Pattern

Digit DP: count strings up to a bound by walking along it one letter at a time. Here the state carried between letters is how much of `evil` the string's end matches, which comes from KMP.

## Key insight

Only one fact about a string's past matters: the length of the longest start of `evil` that ends it. Strings that share that length have the same future, so they can be counted together.

## Questions that lead there

1. Show `question`. What makes a string good?
2. How would you count them with no cleverness at all? Show `every-string`, then step through it.
3. How many strings could the range hold when `n` is 500?
4. Two bounds at once are awkward. If you could count good strings up to any one bound, how would you get the range? Show `two-counts`, then step through it.
5. After taking away the count up to `s1`, which string is missing, and when should it come back?
6. You build a string letter by letter. What must you remember, to know whether the next letter finishes `evil`?
7. Your string ends in `aa` and `evil` is `aab`. What do you remember after another `a`? Show `overlaps`, then step through it.
8. So which earlier row tells you what a wrong letter does? Show `moves`, then step through it.
9. Walk along the bound. When does a string go below it, and what may such a string do next?
10. What happens to the bound's own start when it comes to hold `evil`? Show `walk`, then step through it.

## Traps

- **Losing the lower bound.** Subtracting the two counts takes the lower bound away too. Let them run `lower-bound-trap`.
- **Always adding 1 back.** That is right only when the lower bound is good. Let them run `single-bad`.
- **Going back to 0 on every wrong letter.** Ask what is left of the match after "a" and then another "a", when the piece is "ab". Let them run `example-3`.
- **Letting strings leave a bound that already holds the piece.** They would hold it too. Let them run `example-4`.
- **A negative answer after the subtraction.** Both counts are remainders, so the first can be the smaller one. Ask what C++, Java and JavaScript give for a negative number modulo another.

## Prerequisites

- Counting with a small array of states that is updated once per letter.
- Alphabetical order: two strings are compared at the first letter where they differ.
- Adding and subtracting modulo a number.
- Helpful: finding a piece of text inside a longer one with KMP.
