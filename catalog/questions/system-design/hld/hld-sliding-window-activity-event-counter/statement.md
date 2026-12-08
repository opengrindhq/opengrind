Design a service that records user activity events, such as views, clicks, or taps, and answers how many happened in the last minute, the last hour, and the last day. Product teams and dashboards query these counts constantly, and the answers must reflect recent activity without lag.

Events arrive in a steady, very high volume from many sources, and queries are frequent and need to return quickly. Cover how events are ingested and stored, how each window's count is produced as time moves, and how late or duplicate events are handled so counts stay accurate.
