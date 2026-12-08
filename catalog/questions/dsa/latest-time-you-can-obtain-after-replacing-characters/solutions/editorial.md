## Fill from the left

The hour is the only part that can break the rules, because a 12-hour clock stops at 11. Work left to right and take the largest digit at each question mark that still leaves a valid time.

The first hour digit can be 1 only if the second hour digit is either a question mark or 0 or 1. Otherwise it must be 0. Once the first hour digit is known, the second is 1 if the first is 1, and 9 if the first is 0, since 09 is the largest hour that starts with 0.

The minutes have no link to the hour. The first minute digit is at most 5, and the last is at most 9, so those two are 5 and 9.

Take `s = "?4:5?"`. The second hour digit is 4, so the first hour digit must be 0, because 14 is not a valid hour. The minutes are 5 and a question mark, which becomes 9. The answer is `04:59`.

This is a fixed amount of work for a five-character string, so the time and space are both O(1). A slower method, trying each of the 720 times from 11:59 down, also works and is a useful check. It is less clear, though, and it does not show why each digit is the largest allowed.
