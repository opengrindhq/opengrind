An original string of lowercase English letters can be encoded in two steps. First, cut it into pieces, where every piece is a non-empty substring. Second, choose any of the pieces, possibly none, and replace each chosen piece with its length written in digits. Joining all the pieces in order gives the encoded string. Two replaced pieces that sit next to each other show up as one run of digits, and a run of digits can be read in more than one way.

You are given two encoded strings `s1` and `s2`. Each one holds lowercase letters and digits from 1 to 9. Decide whether one original string could be encoded into both `s1` and `s2`. Return `true` if it could, and `false` otherwise.

## Constraints

- `1 <= s1.length <= 40`
- `1 <= s2.length <= 40`
- `s1` and `s2` contain only lowercase English letters and the digits 1 to 9
- A run of consecutive digits in `s1` has at most 3 digits, and the same holds for `s2`
