## Count in one pass

Counting is the easy half. The hard half is knowing which lines are errors, because a message can hold the word `ERROR` too.

The quick idea is to search each line for `ERROR: ` and take what follows as the message. The picture below runs that on two lines. Only the second is an error. Watch what the first one adds to the counts.

<figure data-figure="error-anywhere"></figure>

The search looks at the whole line, but only one word matters: the level, right after the timestamp.

### Cut each line once

Every line has the same shape: a timestamp, a space, the level, a colon and a space, then the message. The timestamp has no spaces, and the level is a single word. So the first space ends the timestamp, and the first colon and space after it end the level. Whatever comes later belongs to the message, however many colons it holds.

That gives three steps for each line:

1. Drop everything up to the first space.
2. Cut the rest at its first `: `. Before the cut is the level, and after it is the message.
3. If the level is exactly `ERROR`, add one to that message's count.

For the counts, we could take each different message and read the whole log again to count it. With 100,000 different messages that is 10 billion reads. Instead, keep a table from each message to its count so far. One lookup finds the right count, so one pass over the log is enough. A table that finds a value by its key like this is called a hash map.

The picture below runs this on the fourth example. Watch the two lines that are crossed out, and the message that keeps its own colon.

<figure data-figure="count"></figure>

### Put the messages in order

The counts are now right, but they lie in the order the messages were first seen. The answer lists them by message, in character-code order. So sort the messages, then write each one with its count.

<figure data-figure="order"></figure>

Sort the messages before you build the strings. If you sort the finished strings, the count in front decides the order. On this example, `1 db: down` would then come before `2 Disk full`.

The C++ and Java versions use a map that keeps its keys sorted, so they need no separate sort.

### Why it's correct

The first `: ` after the timestamp always ends the level, so each line gets its true level and its whole message. Every ERROR line adds one to exactly one count, and no other line touches the counts. So each count is the number of ERROR lines with that message.

Cutting at the last `: ` looks just as good, but it breaks on the line `00:09:00 ERROR: Db: link lost`. The part before that cut is `ERROR: Db`, which is not `ERROR`, so a real error goes missing.

### Cost

Say the log has n lines. Each line is at most 200 characters long, so cutting it takes constant time. Updating one count in a hash map takes constant time on average. If every line is a different error, there are n messages to sort. That makes O(n log n) time. With a sorted map, each update takes O(log n) time instead, so the total is the same. The counts can hold n messages, so the space is O(n).
