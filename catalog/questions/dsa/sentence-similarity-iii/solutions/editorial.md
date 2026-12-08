## Remove a run of words

Split both sentences into word lists, and make the longer list the one to cut. Inserting words into the shorter sentence is the same as removing a run of words from the longer one. So try every run: for each start and end point, remove the words between them, and check whether what is left equals the shorter list. If one run works, the answer is yes.

This is correct. With at most about 50 words per sentence, the work is O(words³) time and O(words) space, which is fast enough at these limits.

## Match from both ends of the shorter list

Think about what the longer sentence can look like. Its words must be the shorter sentence's words, with one run of extra words placed somewhere between them. So the shorter list must start with the same words as the longer one, and end with the same words, and those two stretches must together cover the whole shorter list.

Scan from the start of both lists while the words match, and call that count `front`. Then scan from the end of both lists while the words match, but never past the words the front scan already used. Call that count `back`. The answer is yes when `front + back` equals the length of the shorter list.

On `Dog runs home` and `Dog home`, the shorter list is `Dog home`:

| Scan | Shorter list | Longer list | Count |
|---|---|---|---|
| From the start | Dog | Dog | front = 1 |
| Then from the end | home | home | back = 1 |

The counts add to 2, the length of the shorter list, so the answer is yes.

This reads each word a fixed number of times: O(words) time, and O(words) space for the split lists.
