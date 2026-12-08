## Track the letters that lack a partner

A palindrome is mirrored around its middle. Every letter has to match a copy of itself on the other side, except possibly one letter that sits alone in the centre. So the question becomes: how many letters are left without a partner?

Walk the string once and keep a set of letters that are still unpaired. When a letter arrives and it is already in the set, it has found its partner, so remove it. When it is not in the set, add it, since it is waiting for a partner. At the end, the string can form a palindrome exactly when the set holds at most one letter.

Walk-through with `aabbc`. The first `a` goes in the set. The second `a` finds it and removes it. The first `b` goes in, the second `b` removes it. The `c` is left alone. The set ends with one letter, so the answer is yes. The palindrome is `abcba`.

Each letter is handled once, and each set operation takes constant time on average, so the time is `O(n)`. The set holds at most 26 letters for lowercase input, so the space is `O(1)`.
