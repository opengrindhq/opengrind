## Try every trip

A cheap departure is only useful if a cheap return comes after it. So we can't just add the two smallest costs.

The sure way is to try every trip. Take each day `i` as the departure, and every later day `j` as the return. Add `departure_costs[i] + return_costs[j]`, and keep the smallest total. The picture below does this on the first example, one trip at a time.

<figure data-figure="every-trip"></figure>

No trip is skipped, so it is correct. But 100,000 days make about 5 billion trips. That is O(n²) time and O(1) space, which is too slow.

## Walk the days once, left to right

Turn the question around. Fix the return day, and ask which departure goes best with it. The picture below fixes day 3.

<figure data-figure="fixed-return"></figure>

The return adds the same cost whichever day we leave. So the only departure worth taking is the cheapest one before that day.

We don't need to search for it each time. When the return day moves one step right, only one more departure is allowed. So we carry the cheapest departure in one variable, `cheapest_departure`, starting with day 0. Each day `j` then does two things, in this order:

1. Add today's return to the carried departure, and keep the smallest total.
2. Compare today's departure with the carried one, and carry the cheaper.

Watch the crosses below. Trying every trip added six totals, and this walk adds three.

<figure data-figure="one-walk"></figure>

This pattern is called a running minimum: one pass, keeping the smallest value seen.

### Why nothing is missed

A departure is dropped only when another one costs no more and is allowed with every later return. So each return day is added to its cheapest departure, and the best trip has a return day too.

### Why the order matters

If we compare first, today's departure can meet today's return. The picture below runs that mistake on departures `[6, 1, 8, 9]` and returns `[5, 0, 7, 9]`.

<figure data-figure="same-day"></figure>

### Two shortcuts that fail

One shortcut adds the two cheapest costs. Another fixes the cheapest departure, then looks for a return after it. On departures `[5, 1, 5]` and returns `[9, 0, 9]` they give 1 and 10. The answer is 5.

<figure data-figure="shortcuts"></figure>

### Edges and cost

With fewer than two days there is no trip, so return -1 before the walk. Otherwise start `best` at the first trip, day 0 to day 1. Starting `cheapest_departure` at 0 would invent a free flight.

Each day takes constant work, so this is O(n) time. We keep two numbers, so it is O(1) space.

## Walk the days once, right to left

We can fix the departure day instead. Then the best partner is the cheapest return after it. Walk from the right, carry that return, and add today's departure to it. Only then compare today's return with the carried one.

<figure data-figure="walk-back"></figure>

It is correct for the same reason, and costs the same: O(n) time and O(1) space. It saves nothing over the first walk, so use whichever you find easier to explain.
