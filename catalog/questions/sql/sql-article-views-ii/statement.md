A museum hands out audio guides. Each row of `audio_plays` is one play: `visitor_no` is the visitor, `stop_code` is the exhibit stop they listened to, and `played_on` is the day, stored as text such as '2026-04-01'. None of these columns is ever NULL.

Find every visitor who played two or more different stops on the same day. Playing one stop several times in a day counts as one stop. Different stops on different days do not count together.

## Output

One column, `visitor_no`, in ascending order. Each visitor appears once, even if they qualify on several days. If nobody qualifies, or the table is empty, there are no rows.
