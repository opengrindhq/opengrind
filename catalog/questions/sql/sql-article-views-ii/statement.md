A museum hands out audio guides. Each row of `audio_plays` is one play. `visitor_no` is the visitor who pressed play, `stop_code` is the exhibit stop whose audio was played, and `played_on` is the day, stored as text such as '2026-04-01'. None of the columns is ever NULL. The same visitor can play the same stop several times on one day, and a visitor can play different stops on different days. The table can be empty.

Return every visitor who, on at least one calendar day, played two or more different stops. Several plays of the same stop on the same day do not count. Plays of different stops on different days do not count either. A visitor who qualifies on several days appears only once.

## Output

One column, `visitor_no`, with one row for each qualifying visitor, in ascending order of `visitor_no`. Each visitor appears once. If nobody qualifies, or the table is empty, there are no rows.
