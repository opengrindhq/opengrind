## Pattern

Work out the whole change on the side, and apply it only once you know it succeeds. The plan itself is greedy: the largest value first, as many notes as possible.

## Key insight

The rule fixes how many notes of each value to use, so one look at each value makes the plan. Whether the plan pays is known only at the end, so the machine's counts must not change before then.

## Questions that lead there

1. Show `question`. The machine holds two 20s, one 50 and one 100. What comes out for 70, and why not the 100?
2. The next request is for 40. What does the machine return, and what does it hold afterwards?
3. For one note value, which two numbers limit how many you can use?
4. When do you find out that a request can't be paid?
5. So what happens if each note leaves the machine as soon as it fits? Show `lost-notes`, then step through it.
6. Which notes were gone after the first refusal, and what did the customer get?
7. Where could you write the counts down instead, until you know? Show `plan-then-pay`, then step through it.
8. In that run, why is only one 50 planned when two would fit? Why is only one 200 planned when three are held?
9. Three 200 notes would make 600. Why is the request still refused?

## Traps

- **Taking notes out before the amount is paid.** Ask: "After a refused request, what should still be in the machine?" Let them run `rejected-keeps-the-500`: the refused 600 has already used up the 500 note.
- **Starting from the smallest note.** Ask which end the rule starts from. In `example-1`, the 70 then uses both 20s, leaves 30 owed and is refused.
- **Looking for another way to pay.** Ask whether the machine may leave out the 500. The test `skipping-the-500` catches it: five 200s make 1000, but the answer is `[-1]`.
- **Forgetting to take the notes out after paying.** Ask what the machine holds after the first request. In `example-1`, the 40 would then be paid with two 20s, though only one is left.
- **Handing out one note at a time.** Ask how many 20s make a billion dollars. The test `billion-twenties` needs 50 million passes of a loop, where one division would do. In Python that runs out of time. A faster language may pass, so ask about the cost too.

## Prerequisites

- A class that keeps values between calls.
- Whole-number division, and what the remainder means.
- Walking a list from the last position to the first.
