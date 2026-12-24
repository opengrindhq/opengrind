## Pattern

Counting how many intervals overlap at once: sort the arrivals and the departures separately, and sweep along both.

## Key insight

The platforms needed are the most trains at the station at one moment. An arrival adds one and a departure takes one away, and it makes no difference whose departure it is. So the two lists can be sorted apart and only counted. At a shared time the arrival counts first, because the train leaving still holds its platform that minute.

## Questions that lead there

1. What is being asked? Show question. Which of these trains can share a platform?
2. Pick one moment. How many platforms are needed right then?
3. Could a moment between two arrivals have more trains than the arrival before it? So which moments are worth checking?
4. Show each-arrival, then step through it. Why does a line that ends at the marked time still count?
5. How much work is that for 100,000 trains? What is being counted again and again?
6. When a train leaves, does it matter which one it was? Show pulled-apart, then step through it.
7. How do you get the platforms in use at one time from the dots alone?
8. Which dot should be taken next, and what does each kind do to the count? Show walk, then step through it. Why can it stop before the last departures?
9. What if an arrival and a departure fall at the same time? Find that step in walk. Then show tie, and let them say what went wrong.

## Traps

- **Letting a departure go first at a tie.** Ask: "Can the train leaving at 1000 hand its platform to the one arriving at 1000?" Let them run `touching-trap`.
- **Counting only the trains that arrive in the same minute.** Ask: "Where is the first train when the third one arrives?" Let them run `long-stays-trap`.
- **Sorting the arrivals but not the departures.** The first departure in the list may not be the earliest one. Let them run `unsorted`.

## Prerequisites

- Sorting a list of numbers.
- Walking two sorted lists together with two indices.
