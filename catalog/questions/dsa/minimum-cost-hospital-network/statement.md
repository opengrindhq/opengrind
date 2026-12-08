There are `cities` cities, numbered from 0 to `cities - 1`. You are given a list of candidate roads. Each road is `[a, b, cost]`: it joins cities `a` and `b`, works in both directions, and costs `cost` to build.

Building a hospital in any city costs `hospital_cost`.

Choose some hospitals and some roads so that every city can reach a hospital by travelling along the chosen roads. A city with a hospital reaches it at no cost. Return the smallest total cost of the hospitals and roads you choose.

## Constraints

- `1 <= cities <= 100000`
- `0 <= roads.length <= 200000`
- Each road is `[a, b, cost]` with `0 <= a < cities`, `0 <= b < cities` and `a != b`
- `0 <= cost <= 10000`
- `0 <= hospital_cost <= 10000`
