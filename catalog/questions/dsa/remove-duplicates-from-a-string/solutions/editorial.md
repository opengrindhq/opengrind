## Look back over the earlier part for each letter

For each position, scan the positions before it from the start, and stop at the first match. If there is no match, the letter is kept. This is correct, and it is the natural first idea.

Its speed depends on the string. With only 26 letters, a letter that appears early is found within a few steps, so typical strings are quick. But a letter whose first copy sits far back costs a long walk for every repeat. A string of 200,000 a's followed by 200,000 z's makes each z walk past all the a's, which is about n^2 / 4 steps. At the limit of 400,000 characters that is far too much work, so this approach fails on that input.

## One pass with a record of the letters kept

Walk the string once and keep a record of the letters already kept. For each letter, if it is not in the record, add it to the answer and to the record. If it is in the record, skip it.

On `programming`, the letters are read in order. The first p, r, o and g are kept. The second r is skipped because r is already in the record. Then a and m are kept, the second m is skipped, and i and n are kept. The last g is skipped. The answer is `progamin`.

Checking the record takes constant time, so the time is O(n). The record can hold at most 26 letters, so the space is O(1) beyond the answer.
