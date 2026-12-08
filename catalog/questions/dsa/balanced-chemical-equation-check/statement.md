A chemical equation is one line of text with exactly one `=`. The part before the `=` lists the reactant molecules, and the part after it lists the product molecules. Molecules on each side are separated by `+`.

Each molecule starts with an optional coefficient: a number that multiplies every atom in that molecule. After it comes a list of elements. An element is one capital letter, optionally followed by lowercase letters, and then an optional number giving how many atoms of it there are. No number means one atom.

Spaces may appear around `+` and `=`, but never inside a molecule.

Return `true` if each element has the same total number of atoms on the left side as on the right side. Return `false` otherwise. Add up each side across all of its molecules before comparing.

## Constraints

- The string has at most 100,000 characters and contains exactly one `=`.
- Every number in the string, whether a coefficient or an atom count, is between 1 and 10,000.
- Each molecule has at least one element.
- Element names are one capital letter followed by zero or more lowercase letters.
