## Score each student, then rank

Nothing here needs a clever trick. It goes wrong in the details: which words count, how often, and who wins a tie.

A report is scored from its own words alone. So work out every score first, one report at a time. Think about the order only when all the scores are known.

### Score the reports

Cut the report into words at the spaces. For each word, there are three cases. A positive word adds 3, a negative word takes 1 off, and any other word changes nothing.

The slow part is finding out which case it is. The lists can hold 20,000 words between them, and all the reports together about 500,000. Reading through the lists for every word could take 10 billion comparisons.

We only ever ask one thing of a list: is this word in it? A hash set answers that in one lookup, however long the list is. So put each list in a set before reading any report.

The picture below scores the fourth example, one word at a time. Watch what `smartly` does, and what the second `smart` does.

<figure data-figure="score-words"></figure>

### Why whole words matter

It is tempting to skip the cutting and search the whole report for each listed word. That breaks in two ways. It finds `smart` inside `smartly`, and it counts a repeated word only once. The picture below runs that version on two reports.

<figure data-figure="anywhere-in-text"></figure>

Cutting first avoids both. Each word is looked up whole, and each copy gets its own lookup.

### Rank the students

The scores alone don't fix the order, because students can tie. The question has a second rule for that: the lower id goes first. So sort by two things, the score and then the id.

The two rules run in opposite directions. Scores go from high to low, but ids go from low to high. Sorting everything in reverse gets the scores right and every tie wrong. The Python code sorts by the pair `(-score, id)` instead. The minus sign turns the highest score into the smallest number, so one ordinary sort obeys both rules.

<figure data-figure="rank"></figure>

After the sort, the answer is the first `k` ids.

### Why it's correct

Every word is looked up exactly once, so each score is what the rules say. No two ids are equal, so the two rules together always say which of two students goes first. That leaves only one possible order, and its first `k` ids are the answer.

The trap is a tie on the cut. In the example, students 25 and 31 both have 2 points, and only one of them fits in the top 2.

### Cost

Building the sets and reading the reports takes time in proportion to their total length. Sorting `n` students takes O(n log n) time. Together that is O(total length of the reports and word lists + n log n).

The sets hold both word lists, and the map holds one score for each student. That is O(n + total length of the word lists) space.
