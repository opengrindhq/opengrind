## Keep a list and scan it

Copies come and go, and at any moment you may be asked how many start a certain way. The count must be right after every insert and every erase.

The simplest way keeps every copy in a list. `insert` adds an entry, and `erase` takes one matching entry out. A question reads the whole list and counts the entries that match.

The picture below steps through the third example, one call at a time. Watch how much each question tints: it reads every copy, whether it matches or not.

<figure data-figure="scan"></figure>

It is always right, because every answer comes from the copies themselves. A set in place of the list would not be. It holds "tea" once however often you add it, so one erase loses every copy. The `duplicate-then-erase` test catches that.

But a question may read every stored letter. That is O(total letters) time for each question and each erase, and O(total letters) space. With thousands of stored words, each question starts from nothing again.

## Count every prefix in a hash map

A question only wants a number, so keep the numbers ready. One hash map holds a count for each whole word. A second holds a count for each prefix, the number of stored copies that start with it.

An insert adds 1 to the word's count and to the count of each of its prefixes. An erase takes 1 from the same counts. Each question is then one lookup.

<figure data-figure="prefixes"></figure>

Watch "te". Its count among the prefixes goes up to 3, but it has no count among the whole words. That is why the two questions about "te" get different answers.

The questions are quick now, but the changes are not. A word of L letters has L prefixes, each up to L letters long. So one insert or erase takes O(L²) time, and a stored word can take O(L²) space. A word of 2,000 letters has about 2 million letters of prefixes.

## Count on a walk through the letters

Each prefix is the one before it plus a letter. So don't store it as a text of its own. Store each letter as a node, linked from the node of the letter before it. Words that start the same share the same nodes. This tree is a trie, or prefix tree.

A node now stands for one prefix, so it can hold that prefix's two counts:

- **pass** is how many stored copies go through this node or stop at it.
- **end** is how many stored copies stop exactly here.

An insert walks the word's letters, makes any missing node, and adds 1 to every `pass` on the way. At the last node it also adds 1 to `end`. An erase walks the same path and takes the same amounts away. A question walks its text once and reads one number: `end` for a whole word, `pass` for a prefix.

The picture below runs the same calls. Watch the two questions about "te". Both walks stop on the same node, but they read different counts there.

<figure data-figure="letters"></figure>

### Why it is correct

A stored copy goes through a node exactly when it starts with the letters on the path to that node. Its insert added 1 to `pass` there, and its erase takes that 1 back. So `pass` is always the number of stored copies with that prefix. The same holds for `end` and whole words.

The trap is an erase that lowers only `end`. The whole-word count is right, but the prefix still counts the copy that left. On `erase-then-prefix-count`, "mo" would count 2 instead of 1.

Erase leaves its nodes in place, even at 0. So a prefix nobody has now can end in two ways. Either its node is there with `pass` 0, or a letter on the way has no node. Both answer 0.

### Cost

Each call takes one step per letter of the text it is given. That is O(L) time, however many copies are stored.

Space is one node for each different prefix ever inserted, so at most the total letters inserted. A repeated copy adds no node, only bigger counts.
