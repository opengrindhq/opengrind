## Pattern

Reading a value from the row before or after, when which one you need depends on the row, and the last row may have no neighbour.

## Key insight

Each seat takes its partner's singer. An odd seat comes first in its pair, so it takes the next seat's singer. An even seat takes the previous seat's singer. "Next" and "previous" go by seat number, never by the order the rows were typed. A last odd seat has no partner, so it keeps its own singer.

## Questions that lead there

1. Look at the rows as they were typed. Which seat is on the first row, and who is Ava's partner? (picture: seats)
2. Seat 1 needs Ben's name, but Ben is on another row. What could we add to each row so that seat 1 can see it? (picture: neighbours)
3. The last seat asks for the singer after it. What does it get, and why? (picture: neighbours)
4. Each row now has a next and a previous singer. Which one does seat 3 take, and which one does seat 4 take? How does the seat number tell you? (picture: choose)
5. Seat 5 is odd, so it takes the next singer. What does it get, and what should it hold? Why does an even seat never need a fallback? (picture: last-seat)
6. Suppose the neighbours follow row_key. Whose row comes right after Ava's, and is that singer in seat 2? (picture: typing-order)
7. How could you spot that this result is wrong without knowing the right one? How many times should each singer appear? (picture: typing-order)
8. Another way is to work out the partner's number and join on it. Which number does Ezra look for, and what does an inner join do with that row? (picture: partner-number)

## Traps

- **Dropping the last seat when the count is odd.** The query joins each seat to its partner with an inner join, so a seat with no partner loses its row. Ask: "How many rows does your answer have when there are five seats?" Let them run `odd-count`.
- **Trusting the order the rows were typed in.** The windows are ordered by `row_key`, so a neighbour is whoever was typed next. Ask: "In the order the rows were typed, which seat comes right after the first row?" Let them run `out-of-order-insert`.

## Prerequisites

- Sorting rows by a number.
- Choosing between two values with a CASE expression.
- Odd and even numbers, and the remainder operator.
- What NULL means, and that a table with no rows is a valid input.
