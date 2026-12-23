Students flag notes on a school noticeboard, and moderators remove some of them.

Each row of `board_flags` is one flag: `post_id` is the note, `flagged_on` is the day of the flag, and `reason` is the reason given, such as 'spam' or 'abuse'. A note can be flagged many times, even on the same day.

Each row of `board_takedowns` is one removal: `post_id` is the note, and `taken_down_on` is the day it was removed. A note can be removed more than once, and a removed note may never have been flagged.

Days are text such as '2026-02-02'. No column is ever NULL. Either table can be empty.

Only flags whose `reason` is 'spam' count. For each day with at least one spam flag, find the share of notes removed:

- Count each note flagged as spam that day once, however many spam flags it has that day.
- A note counts as removed if it has a removal on that day or on any later day. An earlier removal does not count.
- The share is the number of removed notes divided by the number of flagged notes, times 100. Do not round it.

Return the average of these daily shares, rounded to two decimal places. Every day with a spam flag counts equally, and a day with none is left out. If no day has a spam flag, return NULL.

## Output

One row with one column, `avg_removed_pct`.
