## Only the first and last seats matter

One random pick can set off another. Passenger 1 takes someone's seat, that person takes someone else's, and so on. It looks as if we must follow every way this can go.

We could do just that: list every way to board and add up the chances. Try it with three passengers.

<figure data-figure="three-passengers"></figure>

The chance is one half, not the one third that "one seat out of three" suggests. `three-passengers` catches that guess.

But each extra passenger doubles the number of ways to board. With 40 passengers there are already over 500 billion. We could store the answer for each number of free seats and reuse it. That still takes a loop over all `n` passengers, and it doesn't explain why the answer keeps coming out as one half.

So look at one boarding closely. Call a passenger **displaced** when their own seat is taken before they board. Step through the picture and watch when the random picks stop.

<figure data-figure="one-boarding"></figure>

A pick in the middle only displaces somebody else. The picks stop when someone takes one of two seats:

- **Seat 1.** Nobody still waiting owns it, so everyone after that gets their own seat, the last passenger too.
- **Seat `n`.** The last passenger has lost their seat.

Passenger `n` never has a choice, because only one seat is left. **At every pick before theirs, seat 1 and seat `n` are both free, and they are equally likely.** The next picture shows every pick there can be with six passengers. Compare the green and red chances in each row.

<figure data-figure="every-pick"></figure>

Why are both always free? Say passenger `k`, who boards before the last one, is displaced. Passengers 2 to `k - 1` have boarded, so each of their seats is taken, by them or by whoever displaced them. Seat `k` is taken too.

That makes `k - 1` seats for the `k - 1` people on board. Every other seat is free, including seat 1 and seat `n`.

So no pick favours one of the two. The picks can't go on for ever either: each pick in the middle displaces someone who boards later. If passenger `n - 1` is displaced, only those two seats are left. The chance is exactly one half.

An argument like this, where two outcomes can swap places and nothing changes, is called a symmetry argument.

One case is different. With a single passenger, seat 1 and seat `n` are the same seat, so the answer is 1. Returning one half for every `n` fails `example-1`.

The code is one check on `n`. It takes O(1) time and O(1) space.
