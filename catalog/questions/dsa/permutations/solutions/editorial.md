## Insert each value into every slot

Start with one empty ordering. Take the first value and place it in the only slot there is. Then take the next value and put it into every slot of that ordering: before the first value, between, or after it. Repeat for each value. Each step turns every ordering built so far into one or more longer orderings.

This is easy to check, since every ordering of the new value set comes from exactly one older ordering. It copies a list for every insertion, which the next approach avoids.

For `[5, -2, 7]`: after `5` there is `[5]`. After `-2` there are `[-2, 5]` and `[5, -2]`. After `7` each of those gives three more, for six in all.

This takes O(n × n!) time and space, for n values.

## Choose a place by place, then undo

Fill the ordering one place at a time. At each place, try every value that is not used yet. Take one, mark it used, and move to the next place. When the ordering is full, save a copy of it. Then undo the last choice (take the value back out and mark it free) and try the next value.

For `[5, -2, 7]`, the first branch is `5`, then `-2`, then `7`, which is saved as `[5, -2, 7]`. Undoing the `7` frees it, but no other value is free for the last place, so the search goes back one more step. Undoing `-2` frees it, and `7` is tried in the second place, which leads to `[5, 7, -2]`. Continuing in the same way gives all six orderings.

This takes O(n × n!) time, since there are n! orderings with n steps each. The only extra space is the path and the used marks, O(n).
