## Pattern

Mark what has arrived in an array, and keep a pointer on the end of the run that starts at video 1. The pointer only moves forward.

## Key insight

No upload is ever taken back, so a video that has been counted stays counted. Each `longest` call can carry on from the last answer. Only the video just after it can make the run longer.

## Questions that lead there

1. Show `question`. Videos 3 and 2 are up when `longest` is first called. What should it return, and why?
2. Then video 1 arrives. What should the next call return? Why did one upload change the answer by so much?
3. How would you answer a `longest` call with only a set of the videos that are up? Show `scan-again`, then step through it.
4. Look at the second and third `longest` rows. What did the third call learn that the second didn't already know?
5. Can a video that is up ever go missing again? So can the answer ever get smaller?
6. Then where can the next call start? Which single video does it have to look at first?
7. Show `carry-on`, then step through it. What do the crossed cells stand for? Why is one check enough on the third `longest` call, with video 5 already up?
8. Go back to the course of three videos. Video 1 has just arrived, after 3 and 2. How many times will `prefix` move on the next call? Show `one-call`, then step through it. What stops the loop?
9. Someone keeps only the largest video uploaded. Show `largest`, and stop before the last step. What will it return, and what should it return?
10. One `longest` call can take many steps. Go back to `carry-on`: does any video's column turn green twice? Over all the calls, how many times can `prefix` move? So what does one call cost on average?

## Traps

- **Reporting the largest video.** Ask: "Only video 4 is up. Is video 1 up?" Let them run `max-is-not-prefix`.
- **Counting the uploads.** Ask: "Two videos are up. Does that make a run of two?" Let them run `gap-at-start`: the count says 2, and the run is 0.
- **Moving only one video per upload.** Ask: "Videos 2 and 3 are waiting. When video 1 comes, where does the run end?" Let them run `gap-then-fill`: moving by one gives 1, and the answer is 3.
- **Starting again from zero on each longest call.** The answers are right, but the checks repeat. Let them run `rising-session`, which is too slow that way.
- **Reading past the last video.** Ask: "Every video is up. Which one does the loop look at next?" Let them run `single-video` in Python with one slot per video plus the unused slot 0, and no check against n. The read after the only video raises an error.

## Prerequisites

- An array read by position, and a class that keeps its state between calls.
- A loop with two conditions, where the bounds check comes first.
