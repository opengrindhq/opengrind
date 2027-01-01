## Scan every partner for each job

A partner has to be there when the job starts, and still be there when it ends. We also want the lowest number, so a good fit further down the list doesn't count if an earlier partner fits too.

The simplest way is to ask in order. For each job, go through the partners from number 0. Stop at the first one with `start <= s` and `e <= end`, where the job runs from `s` to `e`. If the list runs out, the answer is -1.

The picture below runs this on the fourth example. Each row is a job and each column a partner.

<figure data-figure="every-partner"></figure>

It is correct, because nobody is skipped before the first yes. But a job nobody covers goes through the whole list. With 100,000 partners and 100,000 such jobs, that is 10 billion checks. This is O(n × m) time for `n` partners and `m` jobs, and O(1) space beyond the answer.

## Table of the best partner per window

Look at the jobs instead of the partners. A job is only a start hour and an end hour, and the day has 24 hours. So there are just 300 different jobs. Among 100,000 of them, most are repeats.

So work out the answer for each possible job once, and keep it in a table. Entry `best[s][e]` is the lowest-numbered partner who covers a job from `s` to `e`.

Which entries does one partner belong in? The picture below shows it for partner 0.

<figure data-figure="block"></figure>

Filling the whole block for every partner would work, but it can take 300 writes for each one. There is a cheaper way. Write each partner only in the box of their exact hours, keeping the lower number when two share a box. Then let the numbers spread.

Take the job from `s` to `e`. Anyone who covers a longer job around it covers this one too. So its best partner is the lowest of three numbers:

- the partner with exactly these hours,
- the box above, for the job from `s - 1` to `e`,
- the box to the right, for the job from `s` to `e + 1`.

The picture below fills the table for the same example. Blue is the box a number comes from. Watch the box for 21 to 22: it changes twice, because the box to the right holds a lower number than the box above.

<figure data-figure="fill"></figure>

Rows before the earliest partner's start can be skipped. Nobody covers a job that starts there.

Now each job is one read.

<figure data-figure="lookup"></figure>

### Why nobody is missed

Take any partner who covers `s` to `e`. Either those are their exact hours, or they start earlier, or they leave later. If they start earlier, they also cover the box above. If they leave later, they also cover the box to the right. So the three numbers include everyone.

The order matters. Go down the rows, and from right to left in each row, so both neighbours are final when they are read. Going from left to right reads the right-hand box too early. On `partners = [[0, 24]]` and `jobs = [[3, 4]]`, that mistake returns -1, but the answer is 0.

### Cost

Each partner is written once and each job is read once. Filling at most 300 boxes is a fixed amount of work. That is O(n + m) time. The table has the same size for any input, so it is O(1) space beyond the answer.
