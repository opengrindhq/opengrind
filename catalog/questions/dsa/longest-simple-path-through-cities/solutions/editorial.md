## Write down every order

The longest plan is hard to see coming. The first way to the goal is often a short one, and a route that looks like a detour may visit the most cities.

The simplest way is to try everything. A plan starts at `start` and ends at `goal`. In between come some of the other cities, or none, in some order. Write down every such order. Then check each one from the front: does a route go from each city to the next? If so, it is a plan, so count its cities.

The picture below does this on the fourth example. Watch where each red order breaks.

<figure data-figure="every-order"></figure>

It is correct, because every plan is one of these orders. But most orders use a route that doesn't exist. With 10 cities there are 109,601 orders, even when the cities have only four routes between them.

Filling the middle with `n - 2` cities in every order takes O(n!) time. The list keeps all the orders, so it takes O(n!) space too.

## Walk every route with undo

An order that breaks at its second city is hopeless, whatever comes after. So don't write the whole order first. Build the plan one city at a time, and only take routes that exist.

Start at `start` and take its first route. Keep going until you reach the goal or get stuck. Then go back one city and try its next route.

The picture below walks the same example. Each way down the tree is one try at a plan. Watch city 2: it is a dead end the first time, and part of the longest plan the second time.

<figure data-figure="walk-tree"></figure>

### Marks that come off

A plan may not visit a city twice, so the walk must know which cities are on it. Mark a city on the way in. Skip any route that leads to a marked city. Once every route out of a city has been tried, release it on the way out.

The picture below is the same walk, with its marks. At any moment, the marked cities are exactly the ones on the current plan. The goal needs no mark, because the plan ends there.

<figure data-figure="mark-and-release"></figure>

Following one way as far as it goes before trying the next is called depth-first search. Undoing each choice on the way back is called backtracking.

### Why nothing is missed

At each city the walk takes every route that the current plan allows. So it follows every plan to its end, and the best count sees them all. It always stops, because a plan can't be longer than the number of cities.

The release is what makes this true. Many searches mark a city once and never return to it. That is right for asking whether the goal can be reached. Here the same city can sit on several plans, at a different place in each. The picture below keeps every mark on.

<figure data-figure="never-released"></figure>

That walk returns 3, but the answer is 4. The same mistake fails `dead-branch-trap`.

### Cost

If every pair of cities has routes both ways, no route can be skipped, and the walk still tries every order. That is O(n!) time in the worst case, which is why the limit is 10 cities. With fewer routes it does far less. On 10 cities with four routes, in `wide-gap-shortcut`, it makes only 5 calls where the first approach checks 109,601 orders.

The marks and the calls in progress take O(n) space. The lists of routes take one entry per route, so the total is O(n + r) for `r` routes.
