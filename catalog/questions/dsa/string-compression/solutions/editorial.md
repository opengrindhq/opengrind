## Scan one run at a time

Start at the first character and find where its run ends: the first later position that holds a different character, or the end of the list. Write the run's character. If the run is longer than one, write its length in decimal, one output character for each digit. Then start again at the character just after the run.

Take `x, x, y, z, z, z, z`. The first run is the two x's, so write `x` and then `2`. The y is a run of one, so write only `y`. The four z's become `z` and `4`. The output is `x, 2, y, z, 4`, five characters.

A count of ten or more needs one output character per digit. A run of ten writes `1` and `0`, never a single symbol.

Every input character is passed once while its run is measured, and every output character is written once. The work is O(n) time. The output list is the only storage that grows, so the extra space is O(n) for that output and O(1) beyond it.
