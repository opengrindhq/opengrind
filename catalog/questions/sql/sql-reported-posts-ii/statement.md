A school runs a noticeboard where students post notes. Each note has a `post_id`. Students can flag a note, and moderators can remove it.

Each row of `board_flags` is one flag. `post_id` is the note flagged, `flagged_on` is the day of the flag as text such as '2026-02-02', and `reason` is the reason given, such as 'spam' or 'abuse'. The same note can be flagged many times, on the same day or on different days.

Each row of `board_takedowns` is one removal. `post_id` is the note removed, and `taken_down_on` is the day it was removed. A note can be removed more than once. A removal can also be for a note that was never flagged. No column is ever NULL.

Only flags whose `reason` is 'spam' count. Take the days that have at least one spam flag. Each such day takes part in the result. For a day, look at the distinct notes flagged as spam on that day, so a note flagged twice that day counts once. A note counts as removed for that day when it has a takedown dated on that same day or on any later day. A takedown dated before the flag does not count. The share for the day is the number of its distinct spam-flagged notes that were removed, divided by the number of its distinct spam-flagged notes, times 100. Keep each share unrounded.

Days with no spam flags do not take part, not even as 0. Then average the daily shares over all days that take part, so each day counts equally.

Return one row with the average, rounded to two decimal places. If no day takes part, return one row holding NULL.

## Output

One column, `avg_removed_pct`, with one row holding the average. There is only one row, so the rows can come in any order.
