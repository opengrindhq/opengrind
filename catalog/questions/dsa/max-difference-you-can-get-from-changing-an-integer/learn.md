## Pattern

Greedy: for each result, make one change at the leftmost digit that can move the right way.

## Key insight

Results with the same number of digits are decided at the first place where they differ. So the leftmost digit that can move matters most, and it should move as far as it is allowed. The leading digit may go down only to 1. Any other digit may go down to 0, except a 1 that shares its value with the leading digit.

## Questions that lead there

1. Show `question`. What does one operation do, and what may the result not look like?
2. Both operations start from the original number. Does your choice for `a` limit your choice for `b`?
3. So which result do you want for `a`, and which for `b`?
4. How would you find both with no cleverness at all? Show `every-change`, then step through it.
5. Why is the first result in the first column crossed out?
6. Why did no later column beat the first one?
7. So which digit do you change for each result, and to what? Show `first-place`, one stage at a time.
8. What if the number starts with 9? Which digit can still go up? Show `largest`, then step through it.
9. Why do both 5s change there, and does the second one help or hurt?
10. What if the number starts with 1? Which digits must be left alone, and why? Show `smallest`, then step through it.
11. What are `a` and `b` for 9999? What is `b` for 1010?

## Traps

- **Looking only at the leading digit for the largest result.** Ask: "The number starts with 9. Is there nothing left to raise?" Let them run `lead-nine-trap`.
- **Lowering a 0.** With a leading 1, they pick the first digit that is not 1. Ask: "What does turning a 0 into 0 do?" Let them run `one-zero-trap`.
- **Lowering a later 1.** Ask: "Which other digit changes with it?" On `one-zero-trap` it puts a zero in front.
- **Turning the leading digit into 0.** Ask: "Is that result allowed?" Let them run `example-1`.
- **Changing one copy only.** Ask: "How many digits does one operation change?" Let them run `example-2`.
- **Making the second result out of the first.** Ask: "Which number does the second operation start from?" Let them run `example-3`.

## Prerequisites

- Place value: why the leftmost digit counts most.
- Turning a number into its digits and back.
