A list of chapters has to be printed in a fixed order. Chapter `i` has `chapters[i]` pages.

The printer has a daily limit of `limit` pages. On any one day it can print at most `limit` pages in total.

Each chapter must be printed in full on a single day. A chapter can't be split across two days. Each day, the printer takes a run of chapters from the front of what is left.

Return true if all the chapters can be printed within `days` days, and false otherwise.

## Constraints

- `1 <= chapters.length <= 10^5`
- `1 <= chapters[i] <= 10^4`
- `1 <= limit <= 10^9`
- `1 <= days <= 10^5`
