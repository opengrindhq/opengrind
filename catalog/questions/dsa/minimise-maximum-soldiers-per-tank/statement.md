You have `N` battalions of soldiers (the length of `soldiers`) and `M` tanks (the value `tanks`), with `M` greater than `N`. The array `soldiers` gives the soldier count of each battalion, so battalion `i` has `soldiers[i]` soldiers.

Share out all `M` tanks among the battalions. Every battalion gets at least one tank, and every tank is given to some battalion. The ratio of a battalion is its soldier count divided by the number of tanks it gets.

Return the smallest possible largest ratio over all battalions. An answer is accepted if its absolute or relative error is at most 0.000001.

## Constraints

- `1 <= soldiers.length <= 1000`
- `soldiers.length < tanks <= 10000`
- `1 <= soldiers[i] <= 1000000`
