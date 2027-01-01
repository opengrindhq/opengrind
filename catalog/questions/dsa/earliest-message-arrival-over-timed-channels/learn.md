## Pattern

The earliest arrival from one point to another, where each link opens at a set time: Dijkstra's algorithm, with the later of two times in place of a sum.

## Key insight

A message crosses a channel at the later of its arrival and the channel's start time. So arriving earlier never means crossing later, and the earliest arrival at each process is the only one worth keeping. No channel takes the clock back either. So among the processes not settled yet, the smallest time is final: any other way in comes from a process reached at that time or later.

## Questions that lead there

1. Show `question`. The message is at process 0 at time 0. When can it get to process 1?
2. From process 1, the next channel opened at 2. When does the message cross it?
3. Show `start-time-only`, then step through it. At which step does the search do something the message can't?
4. Write the crossing time as one formula of the arrival and the start time.
5. Show `crossing-time`, one part at a time. Could a later arrival ever cross sooner? So how many arrivals must you keep for each process?
6. Show `passes`, then step through the first pass. Why is process 2 still not reached?
7. Step through the rest. How many passes could a long line of processes need, if its channels were listed in a bad order?
8. Among the processes with a time but not settled yet, which time can never get better? Why?
9. What hands you the smallest time without a scan? Show `settle`, then step through it.
10. Process 2 gets 9 at the first step. Why is that not its answer?

## Traps

- **Taking the start time as the arrival.** Ask: "Where is the message at time 2?" Let them run `early-channel-trap`.
- **Adding the times.** Ask: "Is the number on a channel a length, or a moment on the clock?" Let them run `example-1`: adding gives 8, not 5.
- **Stopping when the destination first gets a time.** Ask: "Could another route still get there sooner?" Let them run `shortest-time-trap`: it gives 50, not 6.
- **Using a channel in one direction only.** Ask: "Channel 1 to 0 is listed that way round. Can the message go from 0 to 1?" Let them run `reversed-endpoints`.
- **Going over the channels once.** Ask what the first channel in the list could carry. Let them run `reversed-endpoints`: one pass says -1, not 6.

## Prerequisites

- A graph stored as a list of channels for each process.
- A min-heap: putting an item in, and taking the smallest out.
