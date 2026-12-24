## One pass with two flags

There are two ways to be monotonic, and the list doesn't say which one to test. The first pair may not tell you either: `10, 10` fits both.

The simplest way is to test both. Walk the list once and check that it never drops. If that fails, walk it again and check that it never climbs. This is correct, and it takes at most two passes.

But both walks compare the same neighbours, so one walk can do both jobs. **A climb rules out "never climbs", and a drop rules out "never drops".** A level step rules out nothing. So the answer is `false` only when the list has a climb somewhere and a drop somewhere.

The code keeps two flags, which are variables that are either true or false. `rose` is set at the first climb, and `fell` at the first drop.

The picture below runs this on the first example. Watch the two cells under the list: a flag being set crosses one out.

<figure data-figure="one-left"></figure>

The first pair is level, so it decides nothing. The code never has to choose a direction. It only waits to be shown a climb or a drop.

The second example has one of each. The picture below shows the walk stopping as soon as both cells are crossed out.

<figure data-figure="none-left"></figure>

### Why it's correct

A flag is never unset, because a later pair can't undo a climb or a drop that already happened. So once both are set, stopping early is safe.

If the walk ends with a flag still unset, every pair was checked and one kind of step never appeared. That is exactly what monotonic means. A list with one value has no pairs, so both flags stay unset and the answer is `true`.

The flags must remember the whole walk, not just the last step. In `[7, 7, 8, 9, 9, 8]`, a level step sits between the climb to 9 and the drop to 8. Code that compares each step only with the one before it never sees a climb next to a drop. It returns `true`, but the answer is `false`.

Equal neighbours are the other trap. Code that wants every step to be strictly up or strictly down rejects `[5, 5, 4]`, which is monotonic.

### Cost

Each pair is compared once, with constant work, so the time is O(n). Only the two flags and the current pair are stored, so the space is O(1).
