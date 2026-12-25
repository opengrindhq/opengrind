## Pattern

Store the words by their letters, so that words that start the same share one path, and keep running counts on that path.

## Key insight

A node stands for one prefix. Count the stored copies that go through it, and a prefix question is one walk and one number. Count the copies that stop there, and a whole-word question is too. Insert and erase change the counts on the whole path, so they are right after any mix of calls.

## Questions that lead there

1. Show `question`. The two questions about "te" get 3 and 0. Why do they differ?
2. What is the plainest way to keep the copies? Show `scan`, then step through it.
3. How many copies does one question read that way? What if 20,000 are stored?
4. The question only wants a number. Which numbers could you keep ready? Show `prefixes`, then step through it.
5. Which counts does one insert change? What does that cost for a word of 2,000 letters?
6. Look at "t", "te" and "tea" among the prefixes. What do they share? Show `letters` and step through the inserts.
7. The second insert of "tea" makes no node. What does it change?
8. Step to the two questions that stop on the "e" node. Which count does each one read?
9. Before you step to the first erase: which counts must go down?
10. After "ten" is erased, its nodes are still there. Why is the answer still right?
11. What does one call cost now, in terms of the text's length?

## Traps

- **Keeping one copy only.** A set stops counting repeats, so erasing one of two copies loses both. Ask how many copies are left. Let them run `duplicate-then-erase`.
- **Erase lowers only the last node.** The prefixes still count the copy that left. Ask which nodes the insert changed. Let them run `erase-then-prefix-count`.
- **A prefix question that counts only exact matches.** Ask whether a longer word starts with the prefix. Let them run `prefix-and-longer-word`.
- **A whole-word question that reads the wrong count.** If it reads how many copies go through the node, a prefix looks like a stored word. Let them run `all-same-word`.
- **Walking to a node that isn't there.** Ask what a question does when nothing is stored yet. Let them run `nothing-stored`.

## Prerequisites

- Maps or arrays looked up by a letter.
- Following a path one step at a time.
