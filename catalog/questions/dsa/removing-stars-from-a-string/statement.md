A string `s` holds lowercase letters and stars (`*`). Each star cancels itself and the nearest letter to its left that is still standing. A letter that has been cancelled cannot be cancelled again.

Handle the stars from left to right. When every star has been handled, return the letters that are still standing, in their original order.

Every star has a standing letter to its left when it is handled, so every star can cancel one.

## Constraints

- `1 <= s.length <= 10^5`
- `s` holds only lowercase English letters and `*`
- Each star has a letter to its left that no earlier star has cancelled.
