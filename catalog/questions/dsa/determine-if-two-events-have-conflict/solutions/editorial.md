## Compare the minutes

Turn each time into a count of minutes from midnight. `09:00` becomes 540, and `10:30` becomes 630. Once both events are pairs of whole numbers, the question is simple.

Two closed ranges clash unless one of them ends before the other begins. That gives two checks, and both must pass:

- The first event starts no later than the second one ends.
- The second event starts no later than the first one ends.

Equal values pass, because "no later than" lets a shared endpoint count as a clash. Each check is a single comparison, so the whole answer takes O(1) time and O(1) space.

Here is the first example. Event 1 runs from 540 to 630. Event 2 runs from 600 to 660. Event 1 starts at 540, which is no later than 660. Event 2 starts at 600, which is no later than 630. Both checks pass, so the events share the moments from 10:00 to 10:30.

If only one of the two checks were made, the answer would be wrong for some pairs of events that never meet. Both checks are needed.
