A delivery company is opening a service centre in a new city. The positions of all its customers are marked on a 2D map. Choose a spot for the centre, anywhere on the map and not only at whole-number coordinates, so that the total straight-line distance from the centre to all the customers is as small as possible.

Given `positions`, where `positions[i]` is `[x, y]` for the ith customer, return that smallest total distance. An answer within 0.00001 of the true value is accepted.

## Constraints

- `1 <= positions.length <= 50`
- `positions[i].length == 2`
- `0 <= x, y <= 100` for every customer
