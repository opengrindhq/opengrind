## Tally words per sender

One person's words are spread over many messages, and the last message can still change who leads. So we need every sender's full count before we can name the winner.

You could take one sender at a time and read the whole chat to add up their words. That is correct, but it reads every message again for each sender. With 10,000 messages from 10,000 senders, that is 100 million looks.

One pass is enough, because each message belongs to exactly one sender. Read it once, count its words, and add them to that sender's count.

### Count the words in one message

One space stands between each word and the next, and there are no spaces at the ends. So a message has one more word than it has spaces. `we go at ten` has 3 spaces and 4 words. A message with no space is still one word.

### Add them to the sender

Keep a table from each sender to their count so far. A table that finds a value by its key like this is called a hash map. A sender who isn't in it yet starts from 0.

The picture below runs this on the fourth example. Watch `ana`, whose words arrive in two messages.

<figure data-figure="totals"></figure>

### Pick the winner

Now go through the table once and keep the best sender so far. A sender takes the lead in two cases:

1. They have more words than the best.
2. They have the same number of words, and their name sorts after the best name.

The picture below does this with the final counts. Watch the last step, where the words tie.

<figure data-figure="pick"></figure>

Comparing two strings with `>` in Python, C++ or JavaScript already uses ASCII order for these names. In Java, `compareTo` does the same.

### Why it is correct

Every word is counted once and goes to the sender of its message, so the counts are exact. The comparison puts one sender ahead of another exactly when the question does. No two entries share a name, so there is always one winner, whatever order the table is read in.

Two slips are easy to make. Counting messages instead of words returns `Bea` on the fourth example, who sends three messages but only 3 words. Ignoring upper and lower case in the tie returns `Omar`, because `o` comes after `a`. The answer is `ana`.

### Cost

Counting spaces reads every character once, so the time is O(total length of the messages). The pass over the table is shorter than that, since there are at most `n` senders. The table holds one entry for each sender, so the space is O(n).
