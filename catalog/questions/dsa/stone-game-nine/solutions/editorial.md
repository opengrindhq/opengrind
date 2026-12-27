## Play out both openings

The hard part is that both players choose, so there seem to be countless games. Trying every order of removals would find the winner. But even 20 stones have more orders than we could ever try. So look for choices that aren't really choices.

A stone's exact value doesn't matter. What matters is how far it is over a multiple of 3: one over, two over, or not at all. Call a multiple of 3 a spare, because taking it leaves the total just as far over as before.

**After the first stone, only one group is safe, apart from the spares.** When the total is one over, a two-over stone completes a multiple of 3 and loses. So the player needs a one-over stone. When the total is two over, the player needs a two-over stone.

The picture below opens with a two-over stone and plays on. Watch how little either player gets to decide.

<figure data-figure="play-out"></figure>

A player may take a spare early, but that changes nothing. It passes the turn and leaves the same group safe. So the number of safe stones is fixed by the opening, whatever order they go in.

That leaves one real choice: which group Alice opens from. The code plays both openings. Alice wins if either one leaves Bob with stones but no safe one.

The leftover stones matter. Take the stones 3, 1, 1. After three safe removals Bob is next, but the row is empty, and that is a win for Bob.

Each opening removes a stone at most once, so this is O(n) time. The three groups hold every stone, which is O(n) space.

## Count the stones by remainder

The game is forced, so we can skip playing it. The three counts already say who runs out first.

Forget the spares for a moment. Alice opens from one group. Bob then needs that same group, Alice needs the other, and so it goes on. **After the opening, Bob only takes from the group Alice opened, and Alice only takes from the other.**

So Alice opens from the group that isn't larger. She has used one of its stones, so Bob runs out first and loses. This needs a stone in both groups. With only one group, Bob takes a second stone from it and Alice is stuck, or the row empties.

Two spares pass the turn twice, so they cancel. An even number of spares changes nothing. The picture below counts the stones from the same example.

<figure data-figure="count-groups"></figure>

An odd number acts like one spare. The player who runs out first takes it, and now the other player is stuck. So Alice wants to be the one who runs out first. She opens from the larger group, and it must be large enough to outlast her. Watch who uses the spare here.

<figure data-figure="one-spare"></figure>

How much larger must that group be? It loses the opening stone. It then loses one more stone than Alice takes from the smaller group. That makes two more than the smaller group holds. With a gap of exactly two, nothing is left over to beat Bob.

<figure data-figure="gap-of-two"></figure>

So there are two rules:

- **Even number of spares:** Alice wins when both other groups have a stone.
- **Odd number of spares:** Alice wins when the other two groups differ by more than 2.

Sorting numbers by what is left after dividing is called counting remainders, here modulo 3.

Three near-misses each use half of this:

- Checking only that both groups have a stone fails on `nine-and-fours`: a 9 and five 4s, the game with one spare above.
- Accepting a gap of 2 fails on `odd-zeros-gap-two`: the stones 3, 1, 1, where the row empties.
- Using the gap rule every time fails on `spread-six`: the stones 4, 6, 8, 12, 14, 1. The groups tie there, but the two spares cancel.

One pass over the stones makes this O(n) time. It keeps three counts, so it is O(1) space.
