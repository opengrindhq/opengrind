## Keep a list and scan it

Store the words in a list. `search` checks membership in the list. `starts_with` looks through every word and asks whether it begins with the prefix.

This is correct and simple. Every prefix question reads every stored letter in the worst case, so its cost grows with the number of stored words. The next approaches avoid the scan.

## Keep every word and every prefix in sets

Store each word in one set, and each of its prefixes in another. Then `search` is one lookup in the word set, and `starts_with` is one lookup in the prefix set.

Each insert copies every prefix of the word, so an insert costs O(L²) time and space for a word of length L. Questions are then fast, but the memory for long words grows quickly.

## Walk one letter per step

Each node holds links to the letters that can come next, and a flag that says a word ends here. To insert, follow the letters from the root, creating a node when a link is missing. Mark the last node. To search, follow the letters and check the flag. To answer `starts_with`, follow the letters only.

Take the calls `insert "cat"`, then `search "ca"`. The path c, a, t exists, but the node after `a` is not marked, so the answer is false. After `insert "ca"`, the same node gets its flag, so `search "ca"` is true.

Each call takes one step per letter, so it costs O(L) time for a word or prefix of length L. Space grows with the total number of letters that are not shared between words.
