## Scan every earlier print

Keep a list of every message printed, with its time. On each call, look through the list for the same message printed less than 10 seconds ago. If one exists, hold the new message back. This is correct, but every call scans all earlier prints, so the cost grows with the number of prints.

## Remember when each message last printed

Only the most recent print of a message matters. A later print always comes after an earlier one, so the older times can be forgotten. Keep a map from message to the time it last printed. On a call, look the message up. If it is missing, or at least 10 seconds have passed since that time, print it and record the new time. Otherwise hold it back and leave the recorded time alone.

Take the first example. `foo` prints at 1 and is recorded. `bar` prints at 2 and is recorded. `foo` at 3 finds 1 in the map and only 2 seconds have passed, so it is held back and the record stays at 1. `foo` at 11 finds 1 and exactly 10 seconds have passed, so it prints and the record becomes 11.

The first approach costs O(p) per call, where p is the number of prints. The second costs O(1) per call and O(d) space, where d is the number of distinct messages.
