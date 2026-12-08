A commuter plans to travel on some days of a year. The travel days are given as a list of whole numbers from 1 to 365, in strictly increasing order.

Three kinds of pass are sold:

- a pass for one day, costing `costs[0]` dollars;
- a pass for seven days, costing `costs[1]` dollars;
- a pass for thirty days, costing `costs[2]` dollars.

A pass bought on day `d` covers day `d` and the days after it, for as many days as the pass lasts. For example, a seven-day pass bought on day 2 covers days 2 to 8. A pass can be bought on any day, including a day with no travel.

Return the least total cost of passes that covers every travel day.

## Constraints

- `1 <= len(days) <= 365`
- `1 <= days[i] <= 365`
- `days` is strictly increasing
- `len(costs) == 3`
- `1 <= costs[i] <= 1000`
