## Insert each value into every slot

Three values are easy to order by hand. With more, it is hard to be sure that none is missed and none comes twice.

So grow the orderings one value at a time. Start with the empty ordering. Take the next value and put it into every slot of every ordering built so far: before the first value, between two values, or after the last.

The picture below does this for the first example. Each step grows one ordering. Watch each line: it names the slot the new value went into.

<figure data-figure="every-slot"></figure>

Nothing is missed and nothing repeats. Take the newest value out of any ordering, and you get the one shorter ordering it grew from. So each ordering is made once, from one parent and one slot.

An ordering of `k` values has `k + 1` slots, so the last slot is after every value. A loop that stops one slot early never puts a new value at the end.

The last column holds `n!` orderings of `n` values each. Building it takes O(n × n!) time. The columns before it are smaller and add little. The space is O(n × n!) too, because a whole column is kept at every step, and every insertion makes a new list.

## Fill one place at a time, then undo

Any answer must write out `n!` orderings, so the time can't drop. The extra memory can. One list is enough if we clean it up after each use.

Fill the list one place at a time. At each place, try every free value: take it, fill the rest, then put it back. Because it is put back, the next try starts from the same list as the last one.

The picture below shows the list for two values. Watch which values are grey, and when each one is free again.

<figure data-figure="take-and-put-back"></figure>

This is backtracking: make a choice, go deeper, undo the choice, and try the next one. The code keeps a `used` flag for each value, so checking whether a value is free takes one step.

With three values the choices form a tree. The next picture walks it, one full ordering at a time. Watch how far back each step goes: only to the nearest place that still has a value to try.

<figure data-figure="choice-tree"></figure>

### Why it's correct

Every ordering is one path through the tree: its first value is the first choice, its second value the next. Each place tries every free value, so no path is missed. Two paths split where they took different values at the same place, so no ordering comes twice.

Two slips break this:

- **Saving the list itself, not a copy.** Every saved entry is then the same list, and it ends up empty.
- **Not undoing.** Take a version that swaps values into place and never swaps back. On `[5, -2, 7]` it returns `[5, -2, 7]` twice, and no ordering that starts with `-2`. The test with `[2, 5, 7, 9]` catches it too.

### Cost

There are `n!` full orderings, and copying each one takes `n` steps. The shorter lists on the way add little: for 6 values there are 720 orderings and 1,957 calls in all. Each call checks `n` flags. That is O(n × n!) time.

The list, the flags and the calls in progress each hold about `n` items. So the extra space is O(n), not counting the answer.
