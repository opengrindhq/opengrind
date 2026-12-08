## Count every window

Every run of k letters is a window. The simplest correct method counts the vowels in each window and keeps the largest count. For each start position that is up to k letter checks, and there are about n windows, so the time is O(n · k) and the space is O(1). At the limits, with k near half of 100,000, this is far too slow.

## Slide one letter at a time

Two windows that start next to each other share all but one letter at each end. So the count changes by at most one when the window moves. The letter entering may be a vowel, and the letter leaving may be a vowel. Each step adds one and removes one.

Start with the first k letters and count their vowels. Then, for each new position, add the new letter's vowel count, subtract the leaving letter's, and compare the count with the best so far.

Walk through `octopus` with k = 4. The first window, octo, holds two vowels, so the best starts at 2. Sliding gives ctop with one vowel, then topu with two, then opus with two. Each step changes the count by at most one. The best stays 2, which is the answer.

Complexity: each letter enters and leaves the window once, so the time is O(n). The space is O(1), since only the count and the best are kept.
