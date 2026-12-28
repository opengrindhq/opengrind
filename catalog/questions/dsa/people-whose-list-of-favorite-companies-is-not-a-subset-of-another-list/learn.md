## Pattern

Test whether one list is contained in another by looking its items up in a set. Do it for every pair, and skip the pairs that can't pass.

## Key insight

Only two things matter about another list: whether it is longer, and whether it has each of my names. A set answers the second in about one step a name. One missing name ends a check, and one list that has them all leaves the person out.

## Questions that lead there

1. Show `question`. Is person 0's list inside someone else's? How did you decide?
2. What exactly did you ask about each of person 0's names? Did it matter where the name was in the other list?
3. If you search the whole other list for every name, what does one pair cost with 500 names in each?
4. What could you keep for each person, so that asking for a name takes about one step?
5. Show `lookups`, then step through it. How many names must be found to say yes? How many must be missing to say no?
6. Must every pair of people be looked up? What can you say about a list that is shorter than mine? What about one of the same length?
7. Show `pairs`, then step through it. Why does the first row stop early? Why does the last row not?
8. When may you say that a person is kept?
9. Does the order of the names matter? Show `in-order`, then step through it. What did the shortcut lose?

## Traps

- **Expecting the names in the same order.** Ask: "Would the answer change if I shuffled one person's list?" Let them run `order-trap`.
- **Counting a person's own list.** Every list holds itself, so everyone is left out. Ask what happens with one person. Let them run `single-person`.
- **Checking the wrong way round.** Ask: "Which of the two lists has to be the longer one?" Let them run `two-nested`.
- **Gathering everyone else's names together.** Ask: "Can two people share the job of holding my names?" Let them run `shared-centre`.

## Prerequisites

- Using a set to ask whether an item is present.
- A loop inside a loop, and stopping the inner one early.
