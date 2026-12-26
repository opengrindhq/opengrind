## Scan every starting value

You can change any element to anything, so the changes are easy. The hard part is choosing which elements to leave alone.

Say `nums` has `n` elements. The finished list is `n` consecutive numbers. Call that a run. An element can stay if its value is inside the run, and only one copy of each value can stay.

Every other element must change. The run has `n` places, so the elements left over always match the missing numbers. The picture below shows it on the fourth example, with the run from 4 to 11.

<figure data-figure="keep-and-fill"></figure>

So the answer is `n` minus the most different values one run can hold.

Which runs must we try? If a run starts below its first kept value, slide it up to that value. It loses nothing. So it is enough to start a run at each value in the list.

For a start `low`, the run ends at `low + n - 1`. Scan all the different values and count the ones inside. Each step of the picture below tries one start.

<figure data-figure="every-start"></figure>

With 100,000 different values, that is 10 billion checks. The time is O(n²), and the set of values takes O(n) space.

## Sort the distinct values and slide a window

Look at the blue boxes in that grid. The run from 1 already held 4, 5 and 8. The run from 4 checked all three again.

There was no need. When the run moves up, its end moves up too. **A value that fitted the last run, and isn't below the new start, still fits.**

So sort the different values. The ones inside a run now sit side by side, from place `left` up to just before place `right`. For each `left`, move `right` forward while its value is at most `high`, the run's last number. The count inside is `right - left`. This is a sliding window.

The picture below runs it on the same list. Watch the grey boxes, which carry over, and the crossed-out ones, which are never checked.

<figure data-figure="slide"></figure>

The brute force made 49 checks here. The window makes 10.

### Why nothing is missed

Each value gets its turn as the start. The values on its left are too small. The value at `right` is too big, and sorting means every later one is bigger still. So `right - left` is the exact count for that start.

### The traps

**Counting repeats.** On `[1, 1, 1, 1, 5]`, a window over the sorted list with its repeats holds all five elements and returns 0. Only one of the 1s can stay, so the answer is 3. Remove the repeats first, but keep `n` as the length of the original list.

**A run that is one too long.** Four consecutive numbers starting at 1 end at 4, not 5. On `[1, 2, 4, 5]`, using `low + n` as the end returns 0. The answer is 1.

### Cost

Sorting takes O(n log n) time. After that, `left` and `right` each move forward at most `n` times, so the slide is O(n). The total is O(n log n). The sorted copy takes O(n) space.
