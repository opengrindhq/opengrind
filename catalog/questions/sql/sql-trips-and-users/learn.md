## Pattern

A share for each group, where only the rows that pass a test on two linked tables are counted.

## Key insight

A crossing counts only when both of its people are unbarred. Apply that test before you count, or the shares come out wrong.

## Questions that lead there

1. On 1 February in the example, how many crossings are there, and which of them does the statement count?
2. Which of those crossings were cancelled? What does the cancelled_by cell hold for the others?
3. Take 2 February. What share do you get if you divide the cancelled crossings by all the crossings that day?
4. How does a crossing reach the barred flag of its passenger and of its skipper? Which table holds that flag?
5. Suppose every crossing on some day had a barred person. Should that day appear in the answer, and with what share?
6. Look at 31 January and 1 March in the example. Are they part of the answer? Why, or why not?
7. What does a third round to at four decimals? Does one sixth round the same way?

## Traps

- **Ignoring the bans.** They count every crossing and skip the test. Ask: 'Would the crossing with a barred passenger on 5 February count?' Let them run `banned-passenger`.
- **Checking one side only.** They test the passenger but not the skipper. Ask: 'What if the skipper is the barred one?' Let them run `banned-skipper`.
- **Reporting an empty day.** A day where every crossing is excluded shows up with a zero. Ask: 'Should 14 February appear, when no crossing that day counts?' Let them run `only-banned-day`.
- **Reading dates outside the range.** They forget the range ends on 28 February. Ask: 'Is 1 March part of February?' Let them run `out-of-range`.

## Prerequisites

- Joining two tables on a key.
- Grouping rows by day and counting them.
- Dividing as a decimal, not as whole numbers.
- Reading a flag column that holds 0 or 1.
