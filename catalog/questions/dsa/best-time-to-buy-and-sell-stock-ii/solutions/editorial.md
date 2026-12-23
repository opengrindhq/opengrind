## Try every plan

We may trade as often as we like, so there is no single best day to buy. Choosing when to sell also changes when we can buy again.

The sure way is to try every plan. Each day has two choices. Wait, or make the one move that is open: buy with no share in hand, sell with one. One move a day is enough, since selling and buying back at the same price changes nothing.

The picture below tries every plan on the prices 3, 1, 5. Each box fills in the most money that its day and the later ones can add. Watch how a box takes the better of its two lines, after a buy takes the price off or a sale adds it.

<figure data-figure="every-plan"></figure>

No plan is skipped, so it is correct. But each extra day doubles the tree. That is O(2^n) time, hopeless for 30,000 days. The recursion goes one call deep for each day, so it takes O(n) space.

## Add up every rise between neighbouring days

Which plans can we skip? Start with the best single trade in the fourth example, and look at what it sits through.

<figure data-figure="long-trade"></figure>

Selling before the fall and buying back after it earns more. And a climb can be cut at any day without losing anything. So holding a share from one day to the next earns that night's change in price, whatever we did before.

That turns one hard choice into many easy ones. **For each night, hold a share if the price rises, and hold nothing if it doesn't.** The profit is the sum of the rises.

The picture below runs this on the fourth example. Each step looks at one night. A rise adds a blue band and grows the total, and a fall or a flat night is crossed out.

<figure data-figure="daily-rises"></figure>

Taking the choice that is best right now, and never going back on it, is called a greedy approach.

### Why nothing is missed

Any plan earns the sum of the changes on the nights it holds a share. Falls only lower that sum, so no plan can beat taking every rise and nothing else.

We can always reach that total, too. Selling and buying are both allowed on the same day, so what we do on one night never blocks the next.

Three shortcuts break this:

- **One trade only.** On `[2, 6, 1, 9, 3, 8]` the best single trade earns 8. The three climbs earn 4 + 8 + 5 = 17.
- **Stopping at the first fall.** On `[1, 3, 2, 5]` that returns 2, but the climb after the fall brings the answer to 5.
- **Selling only when the price falls.** On `[3, 1, 5]` the last climb is never sold, so that returns 0. The answer is 4.

A list with one day has no nights, so the loop never runs and the answer is 0.

### Cost

Each night takes one subtraction and one comparison, so this is O(n) time. Only the total and today's few numbers are kept, so it is O(1) space.
