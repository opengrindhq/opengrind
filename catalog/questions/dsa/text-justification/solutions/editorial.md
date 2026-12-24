## Fill each line, then spread the spare spaces

No single step here is hard. The hard part is that a line can be one of three kinds, and each kind puts its spaces in a different place.

The statement leaves us no choices to search through. Each line takes as many words as fit, and the spaces then follow fixed rules. So build the lines one at a time, in two parts: choose the words, then place the spaces.

### Choose the words

Start a line with the next unused word. Then try the word after it. The line would grow by that word's length, plus one space before it. If the total is at most `max_width`, the word joins. If not, the line is closed, and that word starts the next line.

The picture below does this on the fourth example, at width 12. Each column is as tall as the line would be long with one more word. The shaded band goes up to 12. Watch for the columns that rise past it: that is where a line ends.

<figure data-figure="pack"></figure>

Taking every word that fits is often called greedy line filling. Here it is simply the rule we were given.

### Share out the spaces

Now look at one line. Its words are fixed, so the number of spaces is fixed too. `I`, `go`, `to` and `my` hold 7 letters, which leaves 12 − 7 = 5 spaces for 3 gaps.

You could hand out the spaces one at a time, going round the gaps from left to right. One division gives the same result at once. 5 divided by 3 is 1, with 2 over. Every gap gets 1, and the first 2 gaps get 1 more.

<figure data-figure="spread"></figure>

The extras go one to a gap. Two gaps on a line then never differ by more than one space, which is what "as evenly as possible" means. Putting both extras in the first gap would give 3, 1 and 1.

### The two kinds that don't stretch

A line with one word has no gaps, so there is nothing to divide by. The word goes at the left and the spaces go after it. The last line keeps single spaces between its words, and it is padded at the right end too.

Check for these two before dividing. The picture below builds all three lines of the example, one of each kind.

<figure data-figure="lines"></figure>

### Why it's correct

Each line closes only when the next word doesn't fit, so it holds as many words as it can. No word is skipped or used twice, because the next line starts at the word that didn't fit.

On a stretched line, the shares add up to exactly the spare spaces, so the line is exactly `max_width` long. The other two kinds are padded to that length.

The usual mistake is to stretch the last line as well. On `last-line-trap`, all three words fit on one line of width 9. It must read `aa bb cc` with one space at the end, not a wider first gap.

### Cost

Each word is measured a few times at most, and copied once. The rest of the work is writing spaces. A line can be mostly spaces only when the word after it is long, so two lines in a row always hold at least about half a line of letters. Only the last line's padding has no long word to match it.

So the time is O(total characters + `max_width`), where the characters are those of all the words. The lines we return take the same space.
