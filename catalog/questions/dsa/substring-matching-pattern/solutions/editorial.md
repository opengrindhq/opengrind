## Find the front part, then the back part after it

Cut `p` at its star. The text before the star is the front part, and the text after it is the back part. A match in `s` is a stretch that begins with the front part, then has any characters, then ends with the back part. The back part must come after the front part finishes, so the two cannot share letters.

Look for the front part first, at its earliest place in `s`. Starting as early as possible leaves the most room for the back part, so if any match exists, the earliest one finds it. Then search for the back part only from the point where the front part ends.

If the front part is not in `s` at all, the answer is false. An empty front part or an empty back part always matches, which the search handles without a special case.

Take `s = "sunshine"` and `p = "sh*ne"`. The front part `sh` first appears at position 3. Searching for `ne` from position 5 finds it at position 6, so the answer is true. The star stands for `i`, and the matched substring is `shine`.

Each search is a plain scan of `s`, so the time is O(n * m), where `n` is the length of `s` and `m` the length of the parts. With both lengths at most 50 this is quick, and the extra space is the two parts of the pattern.
