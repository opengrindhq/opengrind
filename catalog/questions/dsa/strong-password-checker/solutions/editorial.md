## Greedy over stretches

Three things can be wrong with a password: its length, the kinds of character it has, and the stretches of three or more equal characters in a row. Count each one.

Count the kinds: how many of lowercase, uppercase and digit are missing. Count the replacements: a stretch of length `L` needs `L // 3` of them, since one replacement breaks up every three characters.

- If the password is shorter than 6, it needs insertions. The answer is the larger of the characters short and the missing kinds.
- If it has 6 to 20 characters, the answer is the larger of the missing kinds and the replacements.
- If it is longer than 20, the surplus characters must go anyway. Spend them on the stretches. Deleting from a stretch saves a replacement once the stretch has shrunk enough. A stretch with length remainder 0 modulo three saves one for one deletion, remainder 1 saves one for two deletions, and remainder 2 saves one for three. Use the cheapest saves first. Any deletions left over save one replacement every three.

Take `aaa111` from the examples: two stretches of three, so two replacements. No uppercase letter is present, so one replacement can also supply it. The answer is 2.

The total is the forced deletions plus the larger of the missing kinds and the replacements left. The stretch scan takes one pass, and the savings are a fixed sweep over the stretches: O(n) time and O(n) space for the list of stretches.
