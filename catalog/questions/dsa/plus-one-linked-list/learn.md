## Pattern

Adding to a number stored from the front, where the change moves against the links. One walk remembers the node where the change will stop.

## Key insight

A one added at the end moves left through nines and stops at the last digit that is not nine. A walk from the head can remember that node, so nothing has to go backwards. A dummy node holding 0 in front takes the one when every digit is nine.

## Questions that lead there

1. Show `question`. Which node holds the ones digit?
2. Show `which-change` with only the number. Add one on paper. What happens to the last digit?
3. Where does the one go next, and where does it stop? Now show how far the one travels.
4. Which digits changed, and which stayed? Now show the number one bigger.
5. There is a nine near the front too. Why didn't it change?
6. So which node do we need to find? Describe it in a few words.
7. The links lead only forward. How can one walk from the head end up knowing that node?
8. Suppose every digit is nine. Which node could take the one? What could we add in front so that there always is one?
9. Show `one-walk`, then step through it. When does the green box move?
10. Once the node is known, what is left to write?
11. Show `all-nines`, then step through it. When is the dummy part of the answer?

## Traps

- **Forgetting the one in front.** Ask: "How many digits does the answer have when every digit is nine?" Let them run `all-nines-pair`.
- **Passing the one only one place.** Ask: "What if the node before is also nine?" Let them run `carry-chain`.
- **Always returning from the dummy.** Ask: "What does the dummy hold if a real digit took the one?" Let them run `single-digit`.
- **Stopping at the first digit that is not nine.** Ask: "Could a later digit stop the one sooner?" Let them run `example-4`.
- **Turning the list into one integer.** In a language with fixed-size integers, ask how many digits one can hold. Let them run `long-random`.

## Prerequisites

- Walking a linked list from the head to the end.
- Carrying a one to the left when adding on paper.
