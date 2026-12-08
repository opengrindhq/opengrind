## Pattern

Judging each row by a rule about its own numbers, and returning a Yes or No label for every row.

## Key insight

Each row needs a yes or no answer, so the rule is a test on every row. A flat set of lengths fails the rule, and a set with a zero side fails it too. A set with all sides equal passes. The test has to get all three edge cases right at once.

## Questions that lead there

1. Take kit 1 by hand. Which sides do you compare, and against what?
2. In kit 2, can any one side be longer than the other two put together? Which side?
3. Kit 4 has sides 6, 2 and 3. Do the two short sides reach the long one?
4. Can a stick of length zero close a shape? What does your test say for a kit with a zero side?
5. Does your test say Yes for a kit whose three sides are all equal?
6. If one pair of sides is long enough, is that enough for all three pairs?
7. Which condition has to hold for every side, and how would you write every side as a test?

## Traps

- **Allowing a flat set.** They use less-than-or-equal and count sides that add up exactly. Ask: "Is a stick as long as the other two sticks together a shape at all?" Let them run `sum-exact-sides`.
- **Rejecting equal sides.** They insist the sides must differ. Ask: "Does a shape with three equal sides count as a triangle?" Let them run `all-equal-sides`.
- **Trusting a zero side.** They forget that every side must be above zero. Ask: "Can a stick of no length still form a corner?" Let them run `zero-side`.
- **Testing one pair.** They accept a kit as soon as one pair is long enough. Ask: "What do the other two pairs say about kit 4 in the example?" Let them run `zero-side`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Writing a CASE expression that returns one label per row.
- Joining several tests together with AND and OR.
- Reading a table where every row holds three numbers for one object.
