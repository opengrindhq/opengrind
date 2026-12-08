## Plain backtracking

From the start of the string, try every dictionary word that begins there. Cut it off, then search the rest the same way. When the whole string is used, save the sentence. Every sentence is one path through these cuts, so trying every path finds them all.

The number of cuts can grow exponentially, but the string is at most 20 characters, so plain backtracking is fast enough here. Use it when you are unsure, then check that you do not repeat any work.

## Memoize the sentences for each position

The sentences that can follow a position depend only on where you are, not on the cuts before it. So compute the list of sentences for each position once and keep it. To build the list for a position, take each word that starts there and join it to every stored list from the position after the word.

Take `s = "gardenhose"` with the words `garden`, `hose`, `gar`, `den`, `ho`, `se` and `hosee`. From position 6 the rest is `hose`, which gives two piece lists: `[ho, se]` and `[hose]`. From position 3 the rest is `denhose`: the word `den` joins each of those, giving `[den, ho, se]` and `[den, hose]`. From position 0 the word `gar` joins both lists from position 3, and the word `garden` joins both lists from position 6. That makes four sentences, and `hosee` never matches.

Time is O(n^2) piece checks, each hashing up to n letters, plus the size of the answer. Space is O(n) positions, each holding its sentences. The memo is what keeps repeated suffixes from being solved again.
