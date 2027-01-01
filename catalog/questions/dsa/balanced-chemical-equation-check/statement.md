A chemical equation is a string with one `=`. Molecules are on both sides of it, separated by `+`, as in `2H2 + O2 = 2H2O`.

A molecule is written in this order:

- An optional number in front, the coefficient. It multiplies every atom in the molecule. No number means 1.
- One or more elements. An element is a capital letter, then zero or more lowercase letters, then an optional number: how many of its atoms there are. No number means 1.

So `2H2O` is 2 molecules, each with 2 atoms of `H` and 1 of `O`. That makes 4 `H` and 2 `O`.

<figure data-figure="question"></figure>

Return `true` if every element has the same total number of atoms on both sides. Otherwise return `false`.

The same element may appear more than once on a side, and an element may appear on one side only. Spaces may appear around `+` and `=`, but never inside a molecule.

## Constraints

- `equation` has at most 100,000 characters.
- Each side has at least one molecule.
- Every number in `equation` is between 1 and 10,000.
