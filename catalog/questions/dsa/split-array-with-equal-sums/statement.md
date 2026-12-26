Given a list of `N` integers, you may pick three of its positions to act as dividers. The dividers are removed, and the remaining values fall into four pieces: everything before the first divider, the stretch between the first and second dividers, the stretch between the second and third, and everything after the third divider.

Every piece must hold at least one value. So no divider can sit at either end of the list, and no two dividers can touch.

Decide whether some choice of dividers makes all four pieces have the same sum. Return `True` if one does, and `False` otherwise.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 1000`
- `-10^6 <= nums[i] <= 10^6`