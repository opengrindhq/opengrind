## Pattern

Dynamic programming over a state machine: at each stop, keep one best total for each route you could be on.

## Key insight

Two trips that reach a stop on the same route have the same choices left, so only the cheaper one matters. Trips on different routes can't be compared, because the one on express has already paid the fee. So each stop needs two totals.

## Questions that lead there

1. Show `question`. Which changes of route cost money, and which are free?
2. How many different trips are there past 3 stretches? And past 100,000?
3. Suppose we keep only the cheapest way to reach each stop. Show `one-arrival`, and step to stop 1. What does it throw away?
4. Step to stop 2. Why would the dearer arrival have been better?
5. Two trips reach the same stop, both on express. One has paid 5 and the other 8. Can the second ever catch up?
6. So what is the least we must remember at each stop?
7. You are on regular at a stop. What are the two ways that could have happened on the last ride? And if you are on express?
8. In which of those moves is the fee paid?
9. What are the two totals at stop 0, before any ride? Show `both-arrivals`, then step through it.
10. At stop 4, why does it pay the fee a second time?
11. Which earlier totals does a new stop read? What can be forgotten?

## Traps

- **Keeping only the cheapest arrival.** The dearer one may have paid the fee already. Let them run `example-4`.
- **Paying the fee on every express ride.** Staying on express costs only the fare. Let them run `express-stay-trap`.
- **Starting the express total at zero.** Boarding express at stop 0 costs the fee too. Let them run `single-stop-express`, where the answer is 3.
- **Paying a fee to go back to regular.** That move is free. Let them run `example-1` and look at the last stop.
- **Updating the regular total too early.** The switch must start from the old regular total. Let them run `example-1` and look at stop 2.

## Prerequisites

- Running totals over an array.
- Choosing the smaller of two options at each step.
