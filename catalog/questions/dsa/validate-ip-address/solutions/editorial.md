## Split on the separator and check each part

The separator tells you which address type to test. Cut the string on dots. If you get exactly four parts, check each one: it must be one to three digits, it must be a number from 0 to 255, and it must not start with a zero unless it is exactly `0`. If all four pass, the answer is `"IPv4"`.

If that fails, cut the string on colons. If you get exactly eight groups, check each one: it must be one to four hex digits. If all eight pass, the answer is `"IPv6"`. Otherwise the answer is `"Neither"`.

Keeping empty parts matters. Cutting `"1.2.3.4."` on dots gives five parts, one of them empty, so it fails the count of four. Some languages drop the trailing empty part unless you ask them to keep it.

On the example `"1.2.3.04"`, the cut on dots gives `1`, `2`, `3` and `04`:

| Part | Length 1 to 3 | Digits only | Leading zero | At most 255 | Passes |
|---|---|---|---|---|---|
| 1 | yes | yes | no | yes | yes |
| 2 | yes | yes | no | yes | yes |
| 3 | yes | yes | no | yes | yes |
| 04 | yes | yes | yes | yes | no |

The last part fails the leading zero rule, so the string is not IPv4. Cutting on colons gives one group, not eight, so it is not IPv6 either. The answer is `"Neither"`.

Each character is looked at a fixed number of times, so the time is O(L) for a string of length L. The split makes a list of parts, so the extra space is O(L).
