## Search for a free suffix from one every time

Finding a free number for one folder is easy. The trouble is a popular name: the more often it has been used, the longer the search for its next free number.

Start with the plain way. Keep every name in use in a hash set, a collection that can say at once whether it holds a name. If the name asked for isn't in the set, the folder keeps it. If it is, try `name(1)`, then `name(2)`, and so on, until one is free. Add whatever name the folder got to the set.

The picture below runs this on the fourth example. Each row is one request, and each column is a name it can try. Watch the `doc` rows get longer.

<figure data-figure="from-one"></figure>

The answers are right, because every number is tried in order. But the last row crosses out four numbers that earlier rows had already dealt with.

These seven requests check 14 numbered names. If all 50,000 requests ask for the same name, there are more than a billion checks. That is O(n²) checks in the worst case, with O(n) names stored.

## Remember the next suffix for each name

A name in use is never given back. So once `doc(1)` is taken, no later `doc` can ever get it. The next search for `doc` can start just after the number the last one ended on.

Keep a second table, a hash map from each name to the next number to try. A name searched for the first time starts at 1. After a folder gets number `k`, store `k + 1` for the name it asked for.

The picture below runs the same requests. Watch the orange cells: these are the numbers skipped with no check.

<figure data-figure="resume"></figure>

This time 6 numbered names are checked instead of 14. `doc(2)` has a number of its own in the table, because its suffixes, such as `doc(2)(1)`, are different names from those of `doc`.

### Why the answer is still the smallest

Every number below the remembered one was found taken, or was given out by an earlier search. Those names are still in use, so skipping them can't miss a smaller answer. From there we try each number in order and take the first free one.

### Why we still check

The remembered number is only where to start. Its name may be in use already, because someone can ask for a bracketed name in full. The picture below shows a version that hands out the number without looking, on the test `typed-suffix-first`.

<figure data-figure="no-check"></figure>

The third folder should get `k(2)`. The check against the set finds `k(1)` taken and moves on.

### Cost

Each request that searches ends with one free name, so there are at most `n` successful checks. A failed check finds a name in use, such as `doc(2)`. Only a search for `doc` can run into it, and that search never looks at number 2 again. So there are at most `n` failed checks too.

Each check builds and looks up a name of up to `L` characters, so the time is O(n × L). The set and the table hold at most `n` names each, which is O(n × L) space.
