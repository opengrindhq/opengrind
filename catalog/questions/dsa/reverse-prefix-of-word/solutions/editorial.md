## Find the letter, then reverse the front

Only the front of the word changes. Everything after the first occurrence of the letter stays exactly as it is. So the work is to find that position, reverse the front of the word up to it, and join the two pieces back together.

First search for the letter. If it is not in the word, nothing changes, so return the word. If it is, the part to reverse runs from the start up to and including that position.

Take `hello` with the letter `l`. The first `l` is at index 2. The front part, `hel`, reversed is `leh`. The rest, `lo`, stays the same. Joined, the result is `lehlo`.

Finding the letter takes one scan, and reversing the front takes another. Both are O(n) time, where n is the length of the word. Building the new word takes O(n) space, since strings cannot be changed in place in every language.

Take care to include the letter in the reversed part. Stopping one place early leaves the letter behind the reversal, so the answer is wrong.
