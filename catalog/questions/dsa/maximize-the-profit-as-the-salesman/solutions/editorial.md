## Scan every offer at every house

One big offer can block two smaller ones. Is it worth it? That depends on what the smaller ones pay together, so looking at one offer at a time can't tell us.

Accepting the best paid offer first looks reasonable. The picture below runs that rule on three offers.

<figure data-figure="best-paid"></figure>

Trying every set of offers would be correct, but each new offer doubles the number of sets. So let's ask a smaller question first: what is the most gold we can earn from only the first few houses?

Go through the houses from left to right. For each one, work out the most gold from that house and every house before it. The last house has only two possibilities:

- **No accepted offer ends there.** Then it adds nothing, and the answer is the same as for the house before it.
- **An accepted offer ends there.** Then the offer fills all its houses. We earn its gold, plus the most we could earn from the houses before it starts.

We don't know which is best, so we work out each one and keep the largest. The picture below does this for the fourth example. Watch the green box: it sits just before the offer starts, and it is always filled in already.

<figure data-figure="fill-boxes"></figure>

Building each answer from smaller answers we kept is called dynamic programming. In the code, `best[k]` is the most gold from the first `k` houses. So the box under house 3 is `best[4]`, and the box just before an offer is `best[start]`.

### Why it is correct

The best choice for the first few houses either has an offer ending at the last of them, or it doesn't. We try both, with every offer that ends there. The other accepted offers must end before this one starts, and `best[start]` is the most those can pay.

### The trap: the wrong box

It is easy to read the box under the offer's first house, `best[start + 1]`. That box may already count gold for that house, so the house is sold twice. On the fourth example that mistake returns 20, but the answer is 14.

### Cost

For each house, we scan the whole list of offers. The picture below counts those looks.

<figure data-figure="looks"></figure>

With `n` houses and `m` offers, that is O(n × m) time. For 100,000 of each, it means 10 billion looks. The boxes take O(n) space.

## Group offers by their last house

An offer only matters at the house where it ends. So the scan at each house keeps asking a question we could answer once.

Read the offers one time, before the walk. Put each one in a list that belongs to its last house, as the picture below shows.

<figure data-figure="group"></figure>

Now walk the houses as before, but let each house read only its own list. The boxes get the same numbers, because each house still sees every offer that ends there. Watch how few cells of the grid are filled this time.

<figure data-figure="own-list"></figure>

The offers don't need sorting. The walk goes through the houses in order, and the lists hand it the right offers at each one.

### Cost

Each offer is put in a list once and read once, and each house copies one box. That is O(n + m) time. The lists and the boxes take O(n + m) space.
