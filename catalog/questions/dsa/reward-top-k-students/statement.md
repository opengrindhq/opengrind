Every student gets one feedback report, and the report decides their score.

You are given a list of positive words and a list of negative words. A score starts at 0. Each positive word in the report adds 3 points, and each negative word takes 1 point off.

- A word counts every time it appears.
- Only whole words count: `smart` does not match `smartly`.
- A word that is in neither list changes nothing.

`report[i]` is the report of the student whose id is `student_id[i]`.

<figure data-figure="question"></figure>

Rank the students by score, highest first. When two students have the same score, the one with the lower id ranks higher. Return the ids of the top `k` students, in ranking order.

## Constraints

- `1 <= positive_feedback.length, negative_feedback.length <= 10^4`
- `1 <= positive_feedback[i].length, negative_feedback[j].length <= 100`
- Every word is made of lowercase English letters.
- No word is in both lists. A list may hold the same word twice; that changes nothing.
- `n == report.length == student_id.length`
- `1 <= n <= 10^4`
- `1 <= report[i].length <= 100`, and the words in a report are separated by single spaces.
- `1 <= student_id[i] <= 10^9`
- All values in `student_id` are different.
- `1 <= k <= n`
