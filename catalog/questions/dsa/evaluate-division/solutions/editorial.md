## Search from the first name

Each equation `A / B = v` gives two facts. `A / B` is `v`, and `B / A` is `1 / v`. Store both as links in a network. Each name lists its neighbours, and each link carries its ratio.

To answer `C / D`, start at `C` with a carried ratio of 1. Each time you move along a link, multiply the carried ratio by that link's ratio. When you reach `D`, the carried ratio is `C / D`, because every link on the way multiplied in its own ratio.

Keep a stack of names still to visit and a set of names already seen. If the search ends without reaching `D`, there is no answer, and the result is `-1.0`. A name that never appears in an equation is not in the network at all, so any query that starts with it gets `-1.0`. That includes `x / x` for an unknown `x`.

Each query visits each name and each link at most once. One query costs O(V + E) time, where V is the number of names and E the number of links. With Q queries the total is O(Q × (V + E)) time, and the network takes O(V + E) space. With at most 20 equations and 20 queries, this is quick and easy to check.

Take the second example, with `x1 / x2 = 4.0` and `x3 / x1 = 0.5`, and the query `x2 / x3`. The search starts at `x2` with 1. The link to `x1` carries 1 × 0.25 = 0.25, since `x2 / x1` is one quarter. From `x1`, the link to `x3` carries 0.25 × 2.0 = 0.5, because `x1 / x3` is 2.0. `x3` is the goal, so the answer is 0.5.
