## Pattern

Compare the first and last row of each group, where a group can have only one row.

## Key insight

Improved means the latest exam beats the earliest one, by date. Scores in between don't count. Number each pair's exams from both ends, so the number one marks the first exam in one count and the last exam in the other. Then fold each pair into one row, with both scores side by side, and compare them.

## Questions that lead there

1. Rae sat Maths and English. How many separate lists of exams does Rae need, and what makes a list? (picture: results)
2. Rae's March exam in Maths was typed in before the January one. Which column tells you which exam came first? (picture: which-order)
3. Each pair now has its own list in date order. If you count along each list, which number does the first exam always get? (picture: both-ends)
4. Lists have different lengths, so the last exam's number changes. How could you count so the last exam always gets the same number too? (picture: both-ends)
5. The first and last scores sit in different rows. How can you get both into one row for each pair? (picture: one-row)
6. Sol sat one exam. What are Sol's first and last scores, and which test removes Sol? (picture: two-tests)
7. Tia starts and ends on the same score. Did Tia improve, and which sign says so? (picture: two-tests)
8. Rae's English drops and then partly recovers. What would a comparison with the lowest score say, and why is that wrong? (picture: loose-tests)
9. Another way writes the pair's last score on every row. On Tia's middle exam, which rows must the window look at to find it? (picture: frame-end)

## Traps

- **Using the row number as the date.** The candidate orders the exams by `result_id`. Ask: "What if the newest exam was typed in first?" Let them run `out-of-order-dates`.
- **Comparing with the lowest score.** The candidate checks the latest score against the lowest one. Ask: "Lou goes from 50 to 40 to 45. Did Lou improve?" Let them run `dip-in-middle`.
- **Accepting a tie as a rise.** The candidate writes at least in place of higher. Ask: "Jun scores 50 and then 50. Should Jun be listed?" Let them run `same-first-last`.
- **Forgetting the count.** The candidate accepts a tie and never counts the exams, so a single exam passes. Ask: "Fay sat one exam. What is it compared with?" Let them run `one-exam-only`.
- **Stopping the window at the current row.** The candidate reads the closing score with a window that ends at each row, so a high middle score passes. Ask: "On Iris's middle exam, which score does your query call the last?" Let them run `same-first-last`.

## Prerequisites

- Grouping rows, and why a group gives one row.
- What a window function is, at least in outline.
- A CASE that gives NULL when its test fails.
- Sorting dates stored as year, month, day text.
