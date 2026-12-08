## Count runs of letters in one pass

First, lowercase the whole paragraph. Then read it one character at a time. A letter adds to the word being built. Any other character ends that word, if there is one. Add a space at the end of the paragraph, so the last word also ends.

When a word ends, check the banned set. A banned word is skipped. Any other word goes into a table that counts how often it appears. Lowercasing first means `Ball`, `ball` and `BALL` all reach the table as `ball`, and a banned word is caught whatever capitals it was written with.

After the scan, go through the table once and keep the word with the largest count. The statement guarantees that the largest count is unique, so no tie-break is needed.

Each character is read once, and each word costs a constant amount to look up. The time is O(n + b), where n is the paragraph length and b the number of banned words, since the banned set takes b steps to build. The space is O(n) for the table and the word being built.

Take the first example, `Dogs bark, cats meow; dogs run!` with `meow` banned. The lowercased scan reads `dogs`, `bark`, `cats`, `meow`, `dogs` and `run`. `meow` is banned and is skipped. The table ends with `dogs` 2, `bark` 1, `cats` 1 and `run` 1. The answer is `dogs`.
