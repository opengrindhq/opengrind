## Compare with every booking

Two events overlap exactly when each one starts before the other ends. Keep a list of the bookings. For a new event, check it against every one; if none overlaps, add it. Each call takes O(k) time, where k is the number of bookings so far, and O(k) space in total.

With at most 1000 calls this is small enough at these limits, so it is a fine answer in an interview.

## Keep the bookings in order and check the two neighbours

Bookings never overlap, so if they are sorted by start they are also sorted by end. A new event can clash only with two of them:

- the last booking that starts before the new start, if it ends after the new start; or
- the first booking that starts at or after the new start, if it starts before the new end.

Find that spot with a search, check those two neighbours, and insert the event if both are clear. With a tree, finding the spot takes O(log k) time. Python and JavaScript here keep a sorted list, so the search is logarithmic but the insert shifts later entries, O(k) in the worst case. Both are fine at 1000 calls.

On `[[2, 8], [6, 12], [8, 9]]`: the first event is stored as 2 to 8. The second starts at 6, so the booking just before it is 2 to 8, which ends at 8, past 6. It is refused. The third starts at 8, so the booking before it ends at 8, which is not past 8. The first booking at or after 8 is none. It is added.

Each event is treated as the half-open time from start to end, so the end moment is free for the next event.
