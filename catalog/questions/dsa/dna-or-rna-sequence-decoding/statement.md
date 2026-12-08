A binary string `s` stands for a DNA or RNA strand. Its opening three characters name the kind: `000` for DNA, `111` for RNA. Everything after that is a run of three-character blocks, and each block is one base:
- `001` gives A
- `010` gives C
- `011` gives G
- `100` gives T, which only DNA uses
- `101` gives U, which only RNA uses

Build the answer as the kind, then a colon, then a space, then the bases in order. For example, a DNA strand with bases A and C reads `DNA: AC`. With no bases after the opening block, the bases part is empty.

## Constraints

- `3 <= len(s) <= 3000`
- `len(s)` is a multiple of 3
- `s` contains only `0` and `1`
- The first three characters are `000` or `111`
- Every later group of three is a nucleotide valid for that type