There are `cities` cities, numbered 0 to `cities - 1`. Every city must be able to reach a hospital, either its own or one in another city, by travelling along roads you build.

- **A hospital** can go in any city, and costs `hospital_cost`.
- **A road** comes from the list `roads`. Each entry `[a, b, cost]` is a road you may build between cities `a` and `b`. It works in both directions. The same two cities may appear in several entries, with different costs.

No roads or hospitals exist yet. Return the smallest total cost of hospitals and roads that lets every city reach a hospital.

<figure data-figure="question"></figure>

## Constraints

- `1 <= cities <= 100000`
- `0 <= roads.length <= 200000`
- Each road is `[a, b, cost]` with `0 <= a < cities`, `0 <= b < cities` and `a != b`
- `0 <= cost <= 10000`
- `0 <= hospital_cost <= 10000`
