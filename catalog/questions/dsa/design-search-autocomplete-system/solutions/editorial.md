## Scan the stored sentences, then sort

Keep a map from each stored sentence to its count. The starting sentences go in with their given counts. When the user types a character, add it to the typed text, and collect every stored sentence that starts with that text. Sort the matches by count, highest first, and by alphabetical order for equal counts. Return the first three. When the user finishes with `#`, add one to that text's count, or store it with a count of one if it is new, then clear the typed text and return an empty list.

Each character scans all stored sentences and sorts the matches. With at most 100 starting sentences, and finished texts adding a few more, that is a few hundred strings per character. The 5000 calls allowed by the statement run quickly, so this is the approach to write. Time is O(S log S) per character, where S is the number of stored sentences. Space is the total length of everything stored.

Take the first example, with sentences `tea time`, `tea cup`, `team` and `tent` and counts 2, 7, 7 and 1. After typing `t`, all four match. Sorting gives `tea cup` (7), `team` (7), `tea time` (2), and `tent` (1). The first three are returned. Ties between `tea cup` and `team` go to `tea cup`, because it is alphabetically first.

A tree of prefixes would make each lookup faster for a large stored set. At these limits the plain scan is simpler and fast enough.
