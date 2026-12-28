## Sort the rows by the chosen exam

One exam decides the order, but every score has to move. Suppose we sort only the scores of exam `k`. In the third example, 83 moves to the top, beside student 0's 48 and 55. That student never scored 83. The scores are in order, and the rows are wrong.

So a score must never lose its student. We could find the highest score left on exam `k`, copy that student's row, and repeat. That is correct, but every round looks at the same scores again. For `m` students it takes O(m²) looks, and a sort needs far fewer.

### Tie each score to its student

The other scores in a row never affect where the row goes. One number per student is enough to settle the order.

So make one small pair for each student: the score on exam `k`, then the row it came from. Sort the pairs, highest score first. Then read the pairs from left to right, and put each student's whole row into the answer.

The picture below runs this on the third example, where `k` is 2. Watch student 2, who has the best score on exam 0.

<figure data-figure="whole-rows"></figure>

The number a sort compares is called its **key**. Many languages let you name the key and sort the rows directly. In Python, `sorted(score, key=lambda row: row[k], reverse=True)` does the whole job. The pairs show what that line does inside.

### Why it's correct

After the sort, each pair has a higher score on exam `k` than every pair to its right. The rows enter the answer in that same order, so exam `k` falls from top to bottom. No two students have the same score on exam `k`, so only one order is right.

Each row is copied whole, so no student gains or loses a score.

Mind the direction. Most sorts put the smallest first. On `score = [[1, 2], [3, 4], [5, 6]]` with `k = 0`, forgetting to reverse gives the rows back as they came. The right answer starts with `[5, 6]`.

### Compare numbers, not text

The scores must be compared as numbers. JavaScript's `sort`, for one, compares values as text unless you give it a comparison. The picture below reads the scores 9, 10 and 100 as text. Watch which score comes out on top.

<figure data-figure="text-order"></figure>

Scores with the same number of digits hide this mistake, because then text and numbers agree. It shows only when the lengths differ.

### Cost

Making the pairs and placing the rows each take one pass over the students. Sorting `m` pairs takes O(m log m) time, and that is the largest part. The number of exams doesn't matter, because a row moves without its scores being read.

The pairs, and the list that holds the rows in their new order, take O(m) space.
