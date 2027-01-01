## Build every order

Anyone with a sick neighbour can be next, so the choices change after every turn. That makes the orders hard to count in one go.

The simplest way is to follow the rule and write every order down. Start with one empty order. Each turn, take every order so far and extend it by each healthy person who stands beside someone sick. After the last turn, count the orders.

The picture below does this for five people with person 2 sick. Watch how the rows split, then compare the finished rows.

<figure data-figure="every-order"></figure>

It is correct, because each turn tries exactly the people the rule allows. But the work grows with the answer itself. Ten people with both ends sick already have 128 orders, and every extra person doubles that. Each order is extended up to `n` times, and each time scans the line. That is O(n² × answer) time and O(n × answer) space.

The finished rows show a pattern. Person 1 is always before person 0, and person 3 is always before person 4. Everything else is free. So we can count without listing.

## Count the groups, then mix them

The sick people cut the line into groups of healthy people. The infection never jumps over a group, so what happens in one group never limits another. That leaves two questions. How many orders can one group have? How do the groups mix?

### Inside one group

A group at the end of the line has a sick person on one side only. The infection walks outward from there, nearest person first. That is one order.

A group between two sick people is open on both sides. The picture below grows every order for a group of three.

<figure data-figure="both-sides"></figure>

Each turn takes the left end or the right end of what is left, so the count doubles. The last person is both ends at once, so the last turn adds no choice. A middle group of `size` people has `2^(size - 1)` orders.

### All groups together

Now forget the rule for a moment. If `total` people are healthy, they can line up in `total!` ways (`total` factorial, `total × (total - 1) × … × 1`).

Look at one group inside those line-ups. Its own people appear in each of their `size!` arrangements equally often, because swapping them around changes nothing for anyone else. So divide the count by `size!`, then multiply by the number of allowed orders. That keeps exactly the line-ups where this group follows the rule.

Do this for every group. Groups don't limit each other, so each one takes its own share of what is left.

The picture below runs it on nine people with persons 2, 3 and 7 sick. Watch the count in the last column.

<figure data-figure="group-by-group"></figure>

Dividing `total!` by the factorial of every group gives a number called a multinomial coefficient. It counts the ways to mix groups whose own orders are fixed.

### Dividing under a modulus

The factorials are kept modulo `10^9 + 7`, and a remainder can't be divided the normal way. We multiply by the modular inverse instead: the number that undoes a multiplication. Because `10^9 + 7` is prime, the inverse of `x` is `x^(MOD - 2)`, found by repeated squaring.

### Where it goes wrong

Giving the end groups the doubling too is the common slip. With five people and person 2 sick, it returns 24. The answer is 6, because person 0 can't be caught before person 1.

An empty group needs care as well. Two sick people side by side have nobody between them, and `2^(size - 1)` would ask for `2^(-1)`. Skip the doubling there.

### Cost

The factorials take `n` steps. Each group then takes one division and one power, and there are at most `n` groups. A power modulo `10^9 + 7` takes about 30 squarings, which doesn't grow with `n`. So this is O(n) time. The factorials need O(n) space.
