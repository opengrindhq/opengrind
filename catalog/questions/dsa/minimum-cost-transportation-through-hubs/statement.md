Goods leave some suppliers, pass through hubs, and arrive at destinations. Each unit travels one route: a supplier, then one hub, then one destination. Sending one unit on that route costs `to_hub[i][j] + from_hub[j][k]`, where `i` is the supplier, `j` is the hub and `k` is the destination.

Supplier `i` can send at most `supply[i]` units in total. Hub `j` can pass on at most `hub_capacity[j]` units in total. Destination `k` must receive exactly `demand[k]` units. Units can be split across routes in any way, and every unit is whole.

Return the least total cost of meeting every destination's demand. If the demand can't all be met, return `-1`.

## Constraints

- `1 <= supply.length <= 100`, `1 <= hub_capacity.length <= 50`, `1 <= demand.length <= 100`
- `to_hub` has `supply.length` rows, each with `hub_capacity.length` columns
- `from_hub` has `hub_capacity.length` rows, each with `demand.length` columns
- `0 <= supply[i] <= 10^4`, `0 <= hub_capacity[j] <= 10^4`, `0 <= demand[k] <= 10^4`
- `0 <= to_hub[i][j] <= 1000`, `0 <= from_hub[j][k] <= 1000`
