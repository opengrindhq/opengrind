## Sort each group on its own

The even positions and the odd positions never trade values, so they are two separate sorting problems. Gather each group, sort it in the direction the statement asks for, and write it back into its positions.

The even positions get sorted upward, and the odd positions get sorted downward. Sorting the odd group downward is the same as sorting it upward and reading it from the end.

Take `[9, 5, 3, 8, 1]`. The even positions hold `9, 3, 1`. Sorted upward they are `1, 3, 9`. The odd positions hold `5, 8`. Sorted downward they are `8, 5`. Writing these back into their positions gives `[1, 8, 3, 5, 9]`.

Sorting each group takes O(n log n) time for n values, and the two groups take O(n) space together.

A simpler approach also works here. Bubble sort compares neighbours and swaps them until the group is in order. It takes O(n^2) time, which is fine because the statement caps the length at 100. Either approach gives the same answer. The gathering approach is the one to reach for when the limits are larger.
