## Pattern

Moving a value to a nearby row, with a special case at the end of the list.

## Key insight

Each seat takes the singer of its partner seat. An odd seat takes from the seat after it, and an even seat takes from the seat before it. The last seat, when the count is odd, has no partner, so its own singer stays.

## Questions that lead there

1. In the example, which seat does the singer of seat 1 end up in, and which seat does the singer of seat 2 end up in?
2. For seat 4, which seat is its partner, and is that seat before it or after it?
3. How can you tell from the seat number alone whether a seat is odd or even?
4. Suppose there are five seats. What should seat 5 hold after the swaps, and why?
5. To see the next seat's singer on the same row as this seat's, what must the seats be sorted by first?
6. If the rows were typed in a jumbled order, would the partner of seat 3 still be the seat numbered 4?
7. What does your answer look like when the table holds only one seat?

## Traps

- **Dropping the last seat when the count is odd.** They pair seats with a join that needs a partner on both sides. Ask: 'How many rows does your answer have when there are five seats?' Let them run `odd-count`.
- **Trusting the order the rows were typed in.** They pick neighbours by the order of entry. Ask: 'In the order the rows were typed, what seat number comes right after the first row?' Let them run `out-of-order-insert`.
- **Forgetting the lone seat.** A single seat has no partner at all, so it must keep its singer. Ask: 'What should the one seat hold, and what does your query hold?' Let them run `single-seat`.

## Prerequisites

- Filtering and sorting rows by a number.
- A CASE expression that picks one value out of two.
- The idea of odd and even numbers, and the modulo operator.
- Reading a result for an empty table and for a table with one row.
