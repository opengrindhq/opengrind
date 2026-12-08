## Split, map and format

The input has three parts separated by spaces: the day with its suffix, the month name, and the year. Split on the spaces to get the three parts.

The day is the number in front of its two-letter suffix, so drop the last two characters and read what is left. The month is a name, so find its position in the list of twelve names and add one, because the list starts at zero. The year is already four digits.

Then print the year, the month and the day in the output form, with a leading zero on the month and the day when they are below ten.

Take `14th Feb 1987`. Splitting gives `14th`, `Feb` and `1987`. The day is `14`. February is at position 1 in the list, so the month is 2. Printing gives `1987-02-14`.

Each step does a fixed amount of work on a string of at most about a dozen characters, so the time is O(1). The output takes O(1) space too.

Two details trip people up. The suffix must come off before the day is read, or the number will not parse cleanly. And the month list is zero-based, so the month needs one added to it.
