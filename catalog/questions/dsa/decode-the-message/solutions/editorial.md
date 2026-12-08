## Map each letter when it first appears

The key decides a substitution. Each letter in the key gets a plain letter, and the plain letters are handed out in order: the first new letter in the key becomes `a`, the next new letter becomes `b`, and so on. Only the first appearance counts. A letter that shows up again later keeps the place it already had. Spaces get no place at all.

So we walk the key once with an empty mapping. When we meet a letter that is not in the mapping yet, we give it the next plain letter. Then we go through the message. Each letter is replaced by its plain letter, and each space stays a space.

Take the key `qwer ty uiop asdfgh jklzxcvbnm` and the message `qwe asd`. The first new letters of the key are q, w, e, r, t, y and so on. So q becomes a, w becomes b and e becomes c. Further along, a is the eleventh new letter, so it becomes k, and s becomes l. Decoding `qwe asd` gives `abc klm`.

Time is O(K + M): one pass over the key of length K and one pass over the message of length M. The mapping holds at most 26 letters, so the extra space is O(1).

The easy slip is the direction. The table maps each key letter to a plain letter, and the message is read through it as written. Building it from plain letter to key letter encodes instead of decoding.
