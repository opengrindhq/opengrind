## Pattern

A value for each row, chosen by a rule: write each half of the rule as a test, join them in one conditional expression, and give every other row a stated value.

## Key insight

Each baker's bonus depends only on that baker's row. The number is odd when dividing it by 2 leaves 1. The name test is about one place and one letter: take the first letter alone and compare it with a capital M, because that comparison tells m from M. When both tests are true the bonus is the wage. Every other baker keeps a row and gets 0.

## Questions that lead there

1. Of these five bakers, who should be paid, and what stops each of the others? (picture: meet)
2. What is left over when you divide 7 by 2, and when you divide 2 by 2? How does that tell you a number is odd? (picture: odd-test)
3. Miles passes the number test. What else does the rule ask about Miles? (picture: odd-test)
4. A pattern for "M, then anything" catches Miles. Who else does it catch, and why? (picture: find-m)
5. If you search the whole name for a capital M, what happens to DeMarco? (picture: find-m)
6. Which place in the name does the rule talk about, and how would you look at that place only? (picture: find-m)
7. Hana passes both tests, and Omar fails one. What should each one's bonus be, and what does your expression give Omar if you don't say? (picture: both-tests)
8. If you put the two tests in a filter, how many rows come back, and how many does the task want? (picture: keep-all)
9. Another pattern test does respect case. What does it use to mean "anything", and what goes wrong with a percent sign? (picture: star)

## Traps

- **A pattern test that ignores case.** It catches a name that begins with a small m, so that baker loses the bonus. Ask: "Does your test tell m from M?" Let them run `lowercase-m-name`.
- **A capital M anywhere in the name.** It looks past the first letter, so DeMarco gets 0. Ask: "Which letter of the name does the rule ask about?" Let them run `m-later-in-name`.
- **No value for the other bakers.** A baker who fails a test gets NULL where the task wants 0. Ask: "What does your query give Omar?" Let them run `one-of-each`.
- **Filtering the bakers.** The bakers who should show 0 have no row at all. Ask: "How many bakers are in the table, and how many rows do you return?" Let them run `one-of-each`.

## Prerequisites

- Choosing columns from one table and sorting the result.
- The remainder of a division, and what it says about odd and even numbers.
- A conditional expression: a test, a value when it is true, and a value for everything else.
- NULL means no value, and it is not the same as 0.
