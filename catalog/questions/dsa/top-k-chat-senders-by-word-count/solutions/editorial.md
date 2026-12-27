## Count words, then sort

No single message tells you who wrote the most. A sender can write one word now and ten more in the last message. So no one can be ranked until every message is counted.

You could take one sender at a time and read the whole chat to add up their words. That is correct, but it reads every message again for each sender. With 100,000 messages from 100,000 senders, that is 10 billion looks.

One pass is enough, because each message belongs to exactly one sender. Three jobs are left: count the words in a text, add them to the right sender, and put the senders in order.

### Count the words in one text

Spaces don't tell you the number of words. A text can start with a space, or have three in a row. What every word does have is one first character. So count those.

A character starts a word when it is not a space and we are not already inside a word. One true-or-false value, `in_word`, remembers which it is. The picture below reads two short texts. Watch what the extra spaces in the second one do.

<figure data-figure="scan"></figure>

They change nothing. Splitting the text at every space and counting the pieces goes wrong here. Extra spaces leave empty pieces, so `eva`'s one word becomes 4 pieces and puts `eva` ahead of `leo`. An empty text has no words either, yet the split gives one empty piece. If you do split, skip the empty pieces.

### Add it to the sender

Keep a table from each sender to their total so far. A table that finds a value by its key like this is called a hash map. For each message, count its words and add them to its sender's total.

The picture below does this for the fourth example. Watch `sam`, who is last after two messages and first at the end.

<figure data-figure="totals"></figure>

The last message is empty. It still goes through the table, and that matters: a sender who only sent empty texts has a total of 0, but can still be one of the `k` names.

### Put the senders in order

The order has two rules that pull in opposite directions. Totals go from high to low, but names go from low to high. A sort puts small things first, so give each sender the key `(-total, name)`. The minus sign turns the totals round. Two keys are compared by their first parts, and by the names only when those tie.

The picture below makes the three keys, sorts once, and takes the first `k = 2` names.

<figure data-figure="rank"></figure>

C++, Java and JavaScript give the sort a comparison instead of a key. It says the same thing: compare the totals, and if they are equal, compare the names.

### Why it is correct

Every word is counted once, at its first character, and goes to the sender of its message. So the totals are exact. The key puts one sender before another exactly when the question does. No two senders share a name, so no two keys are equal and there is only one possible order.

Two slips break the ties. Sorting by total alone leaves tied senders in the order they first wrote, in Python and JavaScript. On the fourth example that returns `sam, leo`. Sorting by `(total, name)` and reversing the list turns the names round too, and also returns `sam, leo`.

### Cost

A text has at most 100 characters, so counting `n` messages takes O(n) time. Sorting `d` different senders takes O(d log d). The table and the sorted list hold one entry for each sender, so the space is O(d).
