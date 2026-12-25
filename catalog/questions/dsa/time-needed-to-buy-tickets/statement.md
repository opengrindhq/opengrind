People wait in a line at a ticket counter. Person `0` is at the front, and person `i` wants `tickets[i]` tickets.

The person at the front buys one ticket, which takes exactly one second. If they want more tickets, they go straight to the back of the line. If not, they leave.

Given the array `tickets` and a position `k`, return how many seconds pass until person `k` has bought all their tickets.

The picture below shows the line of the last example.

<figure data-figure="question"></figure>

## Constraints

- `n == tickets.length`
- `1 <= n <= 100`
- `1 <= tickets[i] <= 100`
- `0 <= k < n`
