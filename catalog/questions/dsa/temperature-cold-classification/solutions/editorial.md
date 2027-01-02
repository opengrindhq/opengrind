## One comparison

There are only two labels, so most readings are easy. The one to think about is 15 itself: is it cold or not?

### The brute force

The plain way is a list with every reading and its label. Write down that -90 is `Cold`, that -89 is `Cold`, and so on up to 60. Then find the reading in the list and return its label.

This works, because the readings stop at -90 and 60. But that is 151 entries to write, and each one is a chance for a mistake. Finding a reading may mean walking past all of them. If the range grew, the list would have to grow with it.

### Ask one question instead

The list has a simple shape. Every `Cold` comes first, then every `Not Cold`, and the label changes only once. So we don't need the list. We only need to know which side of the change a reading is on.

The rule in the question tells us: is the reading below 15? If yes, return `Cold`. If no, return `Not Cold`.

The picture below labels every allowed reading. Watch how far one answer reaches, and which readings are left for the last step.

<figure data-figure="every"></figure>

### Why it is correct

The code asks exactly what the rule asks, so it can't disagree with it. A reading is either below 15 or it is not. It can't be both, and it can't be neither. So every reading gets one label, and no third case is missing.

Negative readings need no extra check. The number -15 is far below 15, so it is `Cold`, and so is 0.

### The trap at 15

"Below 15" does not include 15. In code that is `<`, often called strict less-than. The sign `<=` means "at most", and it lets 15 in.

The next picture tries both signs on the same readings. Three of them are the examples in the question.

<figure data-figure="signs"></figure>

The wrong sign passes every example. Only the test `boundary-fifteen` catches it, because its reading is exactly 15. So when a rule has an edge, always try the edge itself before you say you are done.

One smaller slip is the spelling. The answer is compared letter by letter, so `Not cold` with a small c is wrong.

### Cost

The code makes one comparison, whatever the reading is. That is O(1) time. It stores nothing but the reading, so the space is O(1).

In O terms we gained nothing. The list has a fixed 151 entries, so it is O(1) as well. What one comparison saves is the writing, the walk through the list, and the chances for a mistake. It also works unchanged if the range grows.
