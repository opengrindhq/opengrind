Goods leave some suppliers, pass through hubs, and arrive at destinations. Each unit takes one route: a supplier, then one hub, then one destination. Sending one unit from supplier `i` through hub `j` to destination `k` costs `to_hub[i][j] + from_hub[j][k]`.

There are three limits:

- Supplier `i` can send at most `supply[i]` units in total.
- Hub `j` can pass on at most `hub_capacity[j]` units in total.
- Destination `k` must receive exactly `demand[k]` units.

Units can be split across routes in any way, but every unit is whole.

Return the least total cost that gives every destination what it needs. If that can't be done, return `-1`.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= supply.length <= 100`, `1 <= hub_capacity.length <= 50`, `1 <= demand.length <= 100`
- `to_hub` has `supply.length` rows, each with `hub_capacity.length` columns
- `from_hub` has `hub_capacity.length` rows, each with `demand.length` columns
- `0 <= supply[i] <= 10^4`, `0 <= hub_capacity[j] <= 10^4`, `0 <= demand[k] <= 10^4`
- `0 <= to_hub[i][j] <= 1000`, `0 <= from_hub[j][k] <= 1000`
