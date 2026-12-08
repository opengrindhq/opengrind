## Latest free slot by scanning

Sort the jobs by profit, highest first. Take each job in turn and try to give it a slot. Look for the latest free slot at or before its deadline, and scan down from the deadline until you find one. If there is none, the job is dropped. Taking the latest free slot keeps the early slots open for jobs with short deadlines.

This is correct. Its cost is the scan: when many slots near a deadline are taken, each job walks over them. With up to ten thousand jobs that can be about N squared steps. Space is O(N).

## Union-find over slots

The scan is slow only because it walks over taken slots again and again. Keep a pointer from each slot to the latest free slot at or before it. A taken slot points one step earlier. To find a free slot for a deadline, follow the pointers until one points to itself. Then take that slot and point it one step earlier.

Walk through example 1. The jobs by profit are 100 (deadline 2), 27 (deadline 2), 25, 19 and 15 (each deadline 1). The 100 takes slot 2, and slot 2 now points to slot 1. The 27 starts at slot 2, follows the pointer to slot 1, and takes it. Slot 1 now points to slot 0, which means none is left. The 25, 19 and 15 find nothing. The result is 2 jobs and profit 127.

Sorting takes O(N log N). After that, each job costs almost constant time. Space is O(N).
