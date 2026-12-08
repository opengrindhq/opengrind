## Try every place for the dots

There are three dots and at most 19 gaps between the digits, so try every set of three gaps. Each set cuts the string into four pieces. Keep the set when every piece has one to three digits, no leading zero, and a value up to 255. For 20 digits there are at most 969 sets, so this is quick. It is O(n^3) in general, with constant space besides the answers.

It is easy to get right, but it throws away a whole set even when its first piece already fails.

## Fill the parts left to right and undo a failed choice

Place the first part, then the second, and so on. For each part, try one, two and three digits. Skip a piece that has a leading zero or a value over 255. Otherwise take it and continue from the digit after it. When four parts are placed, record the address if no digits are left. Then undo the last part and try its next choice.

Each part has at most three choices, so the search has at most 3^4 = 81 leaves, and each step checks at most three pieces. That is constant work for at most 20 digits, with constant space besides the answers.

## Walkthrough

Take `19216801`. The first part can be `1`, `19` or `192`. Take `192`. The second part can be `1`, `16` or `168`.

Take `16`, then `80`, then `1`, which uses every digit: `192.16.80.1` is recorded. Undo `1`, `80` and `16`, then try `168` as the second part. The rest is `01`. For the third part, take `0`. The rest is `1`, so the fourth part is `1`: `192.168.0.1` is recorded. The third part `01` is skipped, because it has a leading zero.
