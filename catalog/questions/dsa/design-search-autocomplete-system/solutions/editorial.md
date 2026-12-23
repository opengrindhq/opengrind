## Scan the stored sentences, then sort

The box must answer after every character, and the counts it ranks by change while people type.

The plainest version keeps two things: a map from each stored sentence to its count, and the text typed so far. A new character is added to the text. Then we read every stored sentence, collect the ones that start with the text, and sort them. A higher count comes first, and equal counts follow the alphabet. We return the first three.

A `#` adds one to the count of the typed text, clears the text and returns an empty list.

The picture below runs this on the first example, one character at a time.

<figure data-figure="scan"></figure>

Watch the second `i`. By then "ink" has been typed once more, so it has caught up with "in" and "it", and "ice" loses its place.

It is always right, because each answer comes from the counts themselves. With 100 sentences to start and 5000 calls, it is also fast enough here. But each character reads all S stored sentences and may sort them all, which is O(S log S) comparisons. A box with millions of sentences could not do that.

## Keep the best three on every prefix

The scan works out the same lists again and again. Yet a list for the text "in" changes only when some sentence that starts with "in" is finished. So work the lists out ahead of time, and fix them when a count changes.

Every text that can match is the start of a stored sentence, its prefix. Sentences that start the same share those letters, so store them as a tree with one letter on each node. This tree is called a trie, or prefix tree. On each node, keep the best three sentences that start with its letters.

To store a sentence, follow its letters down from the root, adding the nodes that are missing. At each node on the way, put the sentence in the list, sort, and drop the fourth if there is one.

<figure data-figure="lists"></figure>

Now a typed character is one step down from the node where we stand, and the answer is that node's list. If there is no such node, no stored sentence starts with the text. Longer texts can't match either, so every answer is empty until `#`.

A `#` raises one count. The sentence is stored again by the same walk: it is ranked in the list of every node on its own path. Then we go back to the root.

<figure data-figure="walk"></figure>

### Why a list of three is enough

Finishing a text changes one count, and only upwards. Every other sentence keeps its place next to the others. So the new best three on a node are among its old three and the finished sentence.

A sentence that was dropped has at least three better ones on that node, and their counts never fall. The only way back is to be finished again, and then the walk ranks it again. In the picture, "ink" was dropped from the node for "i" and returns that way.

### Traps

Equal counts need the second rule. In the `tie-needs-text-order` test, "bb" is stored before "ba" with the same count, and "ba" must come first. A finished text that is already stored adds one to its count. Setting it to one fails `hash-adds-count`.

After a character with no node, don't stay on the last good node. "is" matches nothing, even though "i" matched four sentences.

### Cost

A typed character takes one step and reads one short list, however many sentences are stored. A finished text of L characters updates L lists, each with at most four sentences to sort. Building the tree does the same for every starting sentence. Each character adds at most one node, and a list holds at most three references to sentences kept once. So the space is O(total characters stored).
