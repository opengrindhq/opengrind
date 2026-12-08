## One pass with a counter for each group

Go through the text once, from the left. Keep three counters, for lowercase letters, digits, and whitespace. For each character, check the groups in turn. A lowercase letter adds one to the letter count, a digit adds one to the digit count, and a space, tab or newline adds one to the whitespace count. Any other character is skipped.

The first dollar sign ends the reading, so stop there. Characters after it are never looked at.

Take `ab 12<tab>c$xyz`. The reading goes: `a` (letters 1), `b` (letters 2), space (whitespace 1), `1` (digits 1), `2` (digits 2), tab (whitespace 2), `c` (letters 3), then the dollar sign stops it. The answer is `[3, 2, 2]`.

Each character gets one check and at most one counter goes up, so the time is O(N) for a text of N characters. The space is three counters, O(1). This works the same for a stream of any length, which matters if the text is too long to hold.

Check the whitespace group carefully. Only the space, the tab and the newline count. A carriage return is not on the list, and a capital letter is not a lowercase letter.
