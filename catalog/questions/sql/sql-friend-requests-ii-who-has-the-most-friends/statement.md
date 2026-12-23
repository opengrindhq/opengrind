The members of a community allotment swap seeds. Each row of `seed_swaps` is one swap: the member in `sender_name` gave seeds, and the member in `receiver_name` got them. Both names are always filled in, and they are always different. The same two members can swap more than once, and each swap has its own row.

A swap counts for both of its members. Find the member who took part in the most swaps, and how many that was. If several members tie for the most, return all of them. If there are no swaps, return no rows.

Two names are the same member only when they are written exactly the same.

## Output

Two columns: `member`, the name, and `swap_count`, the number of swaps that member took part in. One row for each member with the most swaps, in any order.
