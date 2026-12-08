## Scan from the end

Walk the string from its last character towards its first. Skip spaces. When you reach a letter or a digit, keep moving left until you reach a space or the start of the string. That run is one word: copy it into a list, then carry on from where it began. The list is already in the right order, so joining it with single spaces gives the answer.

Each character is read once, so the time is O(n). The list holds every word, so the space is O(n).

Take `one two three`. The scan reads `three` first, then `two`, then `one`. The list is `three`, `two`, `one`, and joining it gives `three two one`.

## Split and join

Splitting at runs of spaces does the cleaning. Python's `split()` with no arguments treats any run of spaces as one gap and drops the empty pieces at either end. What is left is only the words. Reverse that list and join it with single spaces.

Take `   kettle   on  `. Splitting gives `kettle` and `on`. Reversed, that is `on`, `kettle`, and joined it reads `on kettle`.

Time is O(n) for the single pass over the characters, and O(n) space for the list of words.
