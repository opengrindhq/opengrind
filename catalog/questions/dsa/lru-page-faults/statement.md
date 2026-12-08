Page requests arrive one at a time. Memory holds at most `capacity` pages and starts empty.

For each requested page: if it is already in memory, nothing is loaded and that page counts as used now. If it is not in memory, that is a page fault. When memory is already full, remove the page that has gone unused the longest, then load the requested page.

Return the total number of page faults over all requests.

## Constraints

- `1 <= pages.length <= 10^5`
- `1 <= capacity <= 10^4`
- `0 <= pages[i] <= 10^9`
