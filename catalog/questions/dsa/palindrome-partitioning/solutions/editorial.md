## Walk every palindrome cut

Start at the first letter and look at every piece that begins there. Keep the piece only if it reads the same backwards. Add it to the cut so far, then carry on from where it ends. When the walk reaches the end of the word, record the cut. Then take the last piece back out and try the next option.

Walk through `noon`. Starting at `n`, the piece `n` is a palindrome. Carry on with `oon`. Its first piece `o` is a palindrome, and so is `oo`. Taking `o` leaves `on`, where `o` works and then `n` works: that gives `n, o, o, n`. Taking `oo` leaves `n`, which gives `n, oo, n`. Back at the start, the whole word `noon` is also a palindrome, which gives the third cut. Three ways in total.

Each place where the word can be cut is visited once per path, and each piece is checked in O(n). Every cut that is found is written to the output, so the time is O(n × 2ⁿ) in the worst case, which is the size of the answer. The extra memory is the current cut and the recursion, O(n), not counting the output. At the limit of 16 letters, that is at most 2¹⁵ = 32,768 ways.

No shortcut skips the work: the answer itself must list every cut, so time grows with the output.
