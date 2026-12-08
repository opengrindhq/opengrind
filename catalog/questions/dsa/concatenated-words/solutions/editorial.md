## Recursive split check, no memory

For each word, try every proper prefix that is a listed word, and check that the rest of the word can be split the same way. A word counts when the rest reaches the empty string. The same suffix can be checked many times by different splits, so the time can grow exponentially with the word length. The space is the recursion depth, at most 30.

## Dynamic programming over every substring

Sort the words by length, so that every piece of a word is handled before the word itself. For each word, mark the positions that can be reached by whole listed words. Position i is reachable if some reachable position j has the piece from j to i in the set. Each word takes about L² substring checks, each of length up to L. The space is the set of words.

## Prefix tree, walk forward from each reachable position (optimal)

Sort the words by length, and store each one that has been checked in a prefix tree. For each word, mark position 0 as reachable. From each reachable position, walk the tree one letter at a time. Each time the walk reaches the end of a listed word, mark the position after it as reachable. A word is built if its last position is reachable. No listed word is longer than 30 letters, so each walk stops after at most 30 steps. The total time is about 30 times the number of letters, and the space is the tree.

A word is added to the tree only after it is checked. Then it can never be its own piece.

## Walk through example 1

Take the words red, fish, redfish, blue, fishblue and redfishblue. Once the three-letter and four-letter words are in the tree, redfish is checked. Position 3 is reachable after red, and from there fish reaches position 7, so redfish is built. The word redfishblue is checked the same way: red, then fish, then blue reaches position 11. The output is redfish, fishblue and redfishblue.
