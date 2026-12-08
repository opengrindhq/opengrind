A file system creates folders one name at a time. Each time you ask for a name, the system checks it against every name it has already handed out. If the name is free, the folder keeps it. If the name is taken, the system adds the smallest suffix of the form `(k)` that makes the name free, where `k` is a positive whole number. The suffix is added to the name you asked for, so a name that already carries brackets gets a new pair after them.

Names that were handed out stay taken for good. Only names given before the current request count as taken, so a name that shows up later in the list does not block an earlier one.

Given the names in the order you ask for them, return the name each folder actually gets.

## Constraints

- `1 <= names.length <= 5 * 10^4`
- `1 <= names[i].length <= 20`
- Each name uses only lowercase letters, digits and round brackets.
