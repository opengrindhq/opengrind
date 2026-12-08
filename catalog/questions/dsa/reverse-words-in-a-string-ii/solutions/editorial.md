## Copy the words out and back

Split the sentence into words, reverse the list of words, and write them back with single spaces between. This is simple and linear in time. It breaks the statement's rule, though: the words are copied into a new list, so the extra space grows with the input. It passes every test, but it is not the in-place answer the statement asks for.

## Reverse all, then reverse each word

Reverse the whole list first. The words are now in the right order, but every word is spelled backwards. Then walk the list once. Each time you reach a space, or the end of the list, reverse the word that ends just before it, and start the next word after the space.

Take example-1, "blue sky red". After the first reversal the list reads "der yks eulb". The walk finds three words, "der", "yks" and "eulb", and reverses each one: "red", "sky", "blue". The result is "red sky blue", with the words in reverse order and each one spelled correctly.

Every character moves twice, once in the whole reversal and once in its word's reversal. That is O(n) time. Each reversal swaps characters inside the list, so the extra space is O(1).

The last word needs care. It has no space after it, so the walk must also stop at the end of the list.
