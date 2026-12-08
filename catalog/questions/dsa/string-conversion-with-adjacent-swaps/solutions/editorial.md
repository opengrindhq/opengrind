## Only the counts matter

Adjacent swaps can put the characters of a in any order. So the order of a is irrelevant, and only the number of copies of each letter matters.

## Raise the surplus, letter by letter

Walk from a to z. Let `avail` be the copies of the current letter we have: a's own copies plus any copies raised up from the letter before. Let `need` be the copies b has of that letter.

If `avail` is less than `need`, the answer is no, because letters never go down. Otherwise the surplus, `avail` minus `need`, must rise, and it can only rise in bunches of k. So the surplus must be a multiple of k. If it is, carry it to the next letter. At z nothing can rise, so the surplus there must be zero.

Walk-through on the example a = aaa, b = bba, k = 2:

- Letter a: avail 3, need 1, surplus 2. 2 is a multiple of 2, so carry 2 to b.
- Letter b: avail 0 + 2 = 2, need 2, surplus 0.
- Letters c to z: avail 0, need 0.

The answer is yes.

The work is one pass over a and b to count, then 26 steps. That is O(n) time and O(1) space, using two arrays of 26 counters.
