## Collect every substring

Every substring is a start position and an end position. Put each one into a set. The set's size is the number of distinct non-empty substrings, and adding one gives the count with the empty substring. There are about n squared over two substrings, and each can be up to n characters long, so this costs O(n^3) time and space.

## Insert every suffix into a trie

Every substring starts at some position, so it is a prefix of one of the suffixes. Insert all suffixes into one trie, one character at a time, always starting again from the root. Walking down existing nodes means the text was already seen and adds nothing. Each new node created is exactly one new distinct substring. The root stands for the empty string, so the answer is the number of new nodes plus one.

Walk through `aba`. Insert `aba`: three new nodes, for a, ab and aba. Insert `ba`: two new nodes, for b and ba. Insert `a`: its node already exists, so nothing is new. There are 5 nodes in total, plus the empty string, which gives 6.

Each suffix takes at most n steps, so the whole build is O(n^2) time. The trie holds at most about n squared over two nodes, so space is O(n^2).
