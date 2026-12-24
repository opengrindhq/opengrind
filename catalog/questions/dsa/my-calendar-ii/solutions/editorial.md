## Sweep every booking on each call

Two events may share a moment, but a third may not. So overlapping is not enough reason to refuse an event. We have to know how many events cover each moment.

Time runs up to a billion, so we can't check every moment. We don't need to. The number of open events changes only when one starts or ends.

Keep every accepted event. For a new one, list the starts and ends of all of them, the new event included, in order of time. Walk the list. Add 1 at a start and take 1 away at an end. If the count reaches three, refuse the event.

The picture below runs the first example. Watch the count when the last event is asked for.

<figure data-figure="count-open"></figure>

When a start and an end fall at the same moment, take the end first. That event is already over, so it must not count beside the one starting. In code, the end carries -1 and the start 1, so a plain sort puts the end first.

This walk is called a sweep line. With `n` bookings, one call costs O(n log n) time for the sort and O(n) space. At 1000 calls that is fast enough. But each call counts the whole calendar again, though most of it hasn't changed.

## Keep the bookings and the double-covered stretches

No moment in the calendar is ever inside three events. So a new event can cause a triple booking only where two bookings already overlap. If we keep those stretches in a list, the new event only has to stay out of them.

The picture below runs the fourth example, one call at a time. Watch the third event. It overlaps two bookings and is still accepted.

<figure data-figure="covered-twice"></figure>

Each call has two parts:

1. **Check.** If the new event overlaps any stretch covered twice, refuse it. Stop there and change nothing.
2. **Record.** Compare the new event with each booking. The overlap runs from the later start to the earlier end. If that start comes before that end, add the stretch to the list. Then add the event to the bookings.

The next picture steps through both parts on the same calls.

<figure data-figure="check-then-record"></figure>

### Why it's correct

Suppose a new event would put some moment inside three events. Two bookings already cover that moment. When the second of them was booked, their overlap was recorded. So the check finds it.

The other way round, a stretch in the list is covered by two bookings. Any event that overlaps it really would be the third.

The order matters. A version that records first and then checks can leave a refused event's overlaps behind. The test `refused-leaves-no-trace` catches it: 12 to 14 is refused because of an event that was never booked.

### Cost

The recorded stretches never overlap each other, or some moment would have three events. Each one begins where some booking begins. So there are at most `n` of them. One call reads two lists of at most `n` items, which is O(n) time, and the lists take O(n) space.

A thousand calls make about a million comparisons at most. That is why the simple lists are enough here.
