## Work one week at a time

Sometimes every milestone gets done, and sometimes one big project is left alone and the work stops early. The hard part is telling which, and how many weeks you get.

The direct way is to play the weeks out. Each week, leave out last week's project. Of the others, work on the one with the most milestones left, since it is the hardest to keep apart. Stop when no other project has a milestone left.

The picture below does this for `milestones = [8, 1, 1]`. Watch project 0: it is worked on every second week, until nothing is left to put between its weeks.

<figure data-figure="week-by-week"></figure>

This gives the right count, but it takes one step for every week. Each step looks at all `n` projects, so it is O(n × T) time, where T is the answer. With 100,000 projects of a billion milestones each, T is 10^14. It also takes O(n) space for the milestones left.

## Compare the largest project with the rest

We only need the number of weeks, not the order. The project with the most milestones decides it, because each pair of its weeks needs a week on another project between them.

So lay the weeks out in rows. Each week on the largest project starts a new row, and the other projects fill in after it. The picture below does this for the same example. Watch how many rows get a second week.

<figure data-figure="too-few"></figure>

Call the milestones of all the other projects together `rest`. They can follow the largest project at most `rest` times, and it can take one more week at the end. That is `rest` weeks on the others and `rest + 1` on the largest, so `2 × rest + 1` in all.

### When the others are enough

Now suppose the largest project has at most `rest + 1` milestones. Then every row but the last gets a second week. The picture below shows this for `milestones = [3, 2, 2, 2]`. Watch where project 2 goes: the bottom of one column, then the top of the next.

<figure data-figure="enough"></figure>

More milestones in the other projects only make the rows longer, so they never cause trouble. All 9 milestones get done.

One line covers both cases: the answer is the smaller of `total` and `2 × rest + 1`. The code finds the total and the largest in one pass, so the largest project can be anywhere in the list.

### Why it's correct

**No order does better.** You can never finish more than `total` milestones. The largest project gets at most `rest + 1` weeks, since any two of them need another week in between. The others get at most `rest`.

**This many weeks is always possible.** If the others run out, the rows themselves are an order that reaches `2 × rest + 1`. If they don't, fill the rows down one column and then the next. No project has more milestones than there are rows, so none lands twice in the same row. Each row starts with the largest project, so two weeks on another project never meet across rows.

Two near misses:

- Returning `2 × rest` when the largest project is too big. It forgets that this project can take both the first week and the last. On `[4, 1]` that gives 2, but the answer is 3.
- Always returning `2 × rest + 1`. On `[3, 3, 3, 3]` that gives 19, but there are only 12 milestones.

### Cost

One pass finds the total and the largest, so this is O(n) time. It keeps a few numbers, so it is O(1) space. The total can reach 10^14, so C++ and Java need a 64-bit integer.
