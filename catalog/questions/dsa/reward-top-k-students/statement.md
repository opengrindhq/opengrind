Every student starts with a score of 0. Feedback comes in reports. Each report is a line of lowercase words separated by single spaces, and it belongs to one student.

Two word lists are given. Each positive word in a report adds 3 points to that student's score. Each negative word takes 1 point off. A word only counts when it matches a whole word of the report. Words that appear in neither list count for nothing. No word is in both lists.

Each student has an id. `report[i]` is the report for the student whose id is `student_id[i]`, and every student has exactly one report.

Rank the students by score, highest first. When two students have the same score, the one with the lower id ranks higher. Return the ids of the top `k` students, in ranking order.

## Constraints

- `1 <= positive_feedback.length, negative_feedback.length <= 10^4`
- `1 <= positive_feedback[i].length, negative_feedback[j].length <= 100`
- Every word is made of lowercase English letters.
- No word is in both lists.
- `n == report.length == student_id.length`
- `1 <= n <= 10^4`
- `1 <= report[i].length <= 100`, and the words in a report are separated by single spaces.
- `1 <= student_id[i] <= 10^9`
- All values in `student_id` are different.
- `1 <= k <= n`
