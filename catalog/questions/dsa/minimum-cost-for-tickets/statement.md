You plan to travel on some days of a year. `days` lists those days as numbers from 1 to 365, in increasing order with no repeats.

You can buy three kinds of pass, as many as you like:

- `costs[0]` dollars for a pass that lasts one day;
- `costs[1]` dollars for a pass that lasts seven days;
- `costs[2]` dollars for a pass that lasts thirty days.

A pass covers the day it is bought and the days right after it, until it runs out. A seven-day pass bought on day 2 covers days 2 to 8. You can buy a pass on any day, even one without travel.

Return the least money you can spend so that every travel day is covered.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(days) <= 365`
- `1 <= days[i] <= 365`
- `days` is strictly increasing
- `len(costs) == 3`
- `1 <= costs[i] <= 1000`
