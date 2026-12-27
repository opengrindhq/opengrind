A file system creates folders one at a time. `names` holds the name asked for each folder, in order.

- If no earlier folder has that name, the new folder keeps it.
- If the name is taken, the system adds a suffix `(k)` to the end of it. `k` is the smallest positive whole number that gives a name no earlier folder has.

A name that already ends in brackets is treated like any other: if `doc(2)` is taken, the next one to try is `doc(2)(1)`. A name given to a folder stays taken for good. Names later in the list don't count as taken yet.

<figure data-figure="question"></figure>

Return the name each folder gets, in the same order.

## Constraints

- `1 <= names.length <= 5 * 10^4`
- `1 <= names[i].length <= 20`
- Each name uses only lowercase letters, digits and round brackets.
