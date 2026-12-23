## Try every split

Each candidate has a cheaper city, but we can't always give it to them. Each city must get exactly half the group, so one candidate's place is another's loss.

The simplest way is to try every split. Choose which n candidates fly to A, and the rest fly to B. Add up the fares and keep the lowest total.

The picture below does this on the first example. Four candidates can be split in six ways.

<figure data-figure="every-split"></figure>

It is correct, because every allowed plan is one of these splits. But the number of splits, written C(2n, n), grows very fast. For 100 candidates it is about 10^29, far too many to check.

Pricing one split takes O(n), so the time is O(C(2n, n) × n). The space is O(n), for the group being priced.

## Start in city B, then move the cheapest extras

A tempting shortcut goes down the list and gives each candidate their cheaper city while it has room. The picture below runs it on the test `cheap-first-trap`, where A is cheaper for everyone.

<figure data-figure="city-fills-up"></figure>

The first two took places they hardly needed. So one fare alone doesn't tell us who should go to A. We have to compare a candidate's two fares.

To do that, send everyone to city B first. That plan is easy to price, and now exactly n candidates must move to A. Moving candidate `i` changes the total by `costs[i][0] - costs[i][1]`: the fare to A comes in, and the fare to B goes out.

The picture below works out that change for each candidate in the fourth example.

<figure data-figure="price-of-a-move"></figure>

Here is the insight: a move changes the total by the same amount, whoever else moves. So the best plan is simply the n cheapest moves.

Sort the changes and add the n smallest to the all-B total. In the picture below, watch the total. It falls while moves save money, then rises on the last one, because A still needs a third candidate.

<figure data-figure="cheapest-moves"></figure>

### Why it is correct

Take any other choice of n moves. It uses at least one move we left out, in place of one we made. Every move left out costs at least as much as every move made. So the other total is never lower. Taking the cheapest choice at each step like this is called a greedy algorithm, and comparing it with a swap is an exchange argument.

The trap is sorting by the fare to A instead of the difference. On the test `lowest-a-trap`, the fares are `[[2, 100], [1, 1]]`. The lowest fare to A is 1, so that rule sends candidate 1 there and pays 1 + 100 = 101. But candidate 1 is just as cheap in B. Sending candidate 0 to A costs 2 + 1 = 3.

### Cost

One pass prices the moves, and the sort takes O(n log n) time. The changes and their sorted copy take O(n) space.
