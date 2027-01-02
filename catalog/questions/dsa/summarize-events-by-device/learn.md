## Pattern

Group items with a hash map in one pass, keeping only a small running result for each group. Here the group is a device, and the running result is its latest timestamp and its count.

## Key insight

An event changes only its own device's summary, and the change needs just two numbers: the latest timestamp so far and the count so far. So keep those two for each device, and read the events once.

## Questions that lead there

1. Show `question`. What is the summary for device a, and which events did you look at to get it?
2. If every event came from one device, what would you remember as you read the list?
3. Now there are many devices. What does it cost to read the whole list again for each one?
4. Take the event of device a at time 9. Whose summary can it change, and how?
5. Once 9 has been read, can the 5 from device a ever be the latest? Does its event still matter for anything?
6. So what must you keep for each device, and how would you get to it straight from the id?
7. Show `two-numbers`, then step through it. What is different when a device appears for the first time?
8. At the last step the timestamp is crossed out but the count goes up. Why both?
9. Show `last-read`, then step through it. Which comparison is missing?

## Traps

- **Storing the last timestamp read.** Ask: "Do the events always arrive in time order?" Let them run `latest-first`.
- **Counting only when the latest changes.** The count must go up before, or apart from, the comparison. Ask: "Two events have the same timestamp. How many events is that?" Let them run `same-time`.
- **Merging ids that differ only in case.** Ask: "Is capital A the same device as small a?" Let them run `case-trap`.
- **Treating 0 as missing.** A latest that starts at 0 and is stored only when beaten leaves the device out. Ask: "What if a device's only timestamp is 0?" Let them run `example-2`.

## Prerequisites

- Finding the largest value of a list in one pass.
- Reading and writing a hash map by key, and what that costs.
