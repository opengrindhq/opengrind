## Pattern

A simulation: put the events in time order, then go through them once while keeping each user's state.

## Key insight

An offline event lasts exactly 60, so its end is known the moment it starts. One number per user, the time they are online from, answers every HERE message. It is right only if everything up to that time has been handled, with status changes first when times are equal.

## Questions that lead there

1. Show `question`. The HERE message comes at 7. Who does it count, and how do you know?
2. Which of the three kinds of mention needs to know who is online?
3. For one HERE message and one user, how could you find out from the log alone? What does that cost if you do it every time?
4. Show `in-order` as far as the log as given. If you go down this log as it stands, does the HERE at 40 know that user 1 has left?
5. Now show the log in time order, then the shared time. Two events happen at 40. Which must be handled first, and which rule says so?
6. Show `stretch` as far as the offline bar. User 1 leaves at 40. What is the least you can write down to know, at any later time, if they are online?
7. Show the two ends. Is user 1 online at exactly 40? At exactly 100? So is the comparison "less than" or "at most"?
8. Step through `replay`. Before each step, ask which tallies go up.
9. At the id message, user 1 is offline. Why does their tally still go up, and why by two?
10. Step through `wrong-tie`. What one change to the sort fixes it?

## Traps

- **Sorting by time only.** Ask: "The message and the offline event are both at 5. Which one did your sort put first?" Let them run `message-before-offline`.
- **Skipping a user at the moment they return.** Ask: "They left at 20 and it is now 80. Are they back?" Let them run `example-2`.
- **Trusting the order of the log.** Ask: "Does anything say the events come in time order?" Let them run `example-4`.
- **Sorting the times as text.** Ask: "As text, which comes first, 100 or 90?" Let them run `example-4`.
- **Skipping offline users for an id mention.** Ask: "Which kind of mention cares who is online?" Let them run `example-3`.
- **Counting a repeated token once.** Ask: "The same user is named three times. How many mentions is that?" Let them run `repeated-token`.
- **Searching the text for a user's token.** Ask: "Does the text for user 10 contain the text for user 1?" Let them run `crowd-large`.

## Prerequisites

- Sorting by two things: first by time, then by kind.
- Splitting text on spaces and turning part of it into a number.
- Lists indexed by user number.
