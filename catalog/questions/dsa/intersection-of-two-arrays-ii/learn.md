## Pattern

Match two collections against each other, where each match uses up one item.

## Key insight

A value can only come back as many times as it appears in both lists. Tally the first list once. Then each value in the second list either finds a tally to spend or it doesn't. A set is not enough, because it forgets how many copies there were.

## Questions that lead there

1. If the lists were short, how would you find each match? What would that cost?
2. Why is a set not enough when values repeat?
3. What do you need to remember about a value after you have matched it once?
4. Where could you keep that memory so that each check is quick?
5. Could sorting both lists give the same answer? What would it cost?

## Traps

- **Using a set.** Ask: "What happens when 4 shows up three times in one list and twice in the other?" Let them run `both-sides-repeat`.
- **Reusing a match.** Ask: "Does a match in the second list use up anything in the first?" Let them run `more-in-first`.
- **Spending a tally that is already empty.** Ask: "What if the second list has three 8s and the first has one?" Let them run `more-in-second`.
- **Mishandling the value 0.** Ask what a missing value looks like in their tally, and whether 0 could be mistaken for it. Let them run `zero-value`.

## Prerequisites

- Lists, and a single pass over them.
- Dictionaries or sets, and what a lookup costs.
