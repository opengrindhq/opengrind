## Recurse over every choice, without remembering answers

One turn can fill several places, even places that aren't side by side. It isn't clear which letters should share a turn.

Printing every letter in its own turn always works. It wastes turns when a letter repeats. The picture below prints the fourth example, `asana`, in 3 turns instead of 5. Watch the first turn: it goes over places that will be covered later.

<figure data-figure="print-over"></figure>

So look at the first letter of a stretch, which is a run of neighbouring places. There are two kinds of choice:

- **It gets its own turn.** That is 1 turn, plus the fewest turns for the rest.
- **It shares a turn with a later, equal letter.** That later letter's turn starts early enough to print both. We add the fewest turns for the letters between, and the fewest from the later letter on.

If the letter comes back several times, each place is a choice of its own. Keep the smallest total. The picture below does this for the third example, `mnm`.

<figure data-figure="every-choice"></figure>

This is correct, because it tries every place the first letter could share with. But the last `m` was solved twice, and longer strings repeat whole trees. When all the letters are equal, each extra letter triples the calls. That is O(3^n) time in the worst case. Only one chain of calls is open at a time, so the space is O(n).

## Fill a table of answers for every stretch

The calls repeat, but they only ever ask about a stretch from place `i` to place `j`. A string of 100 letters has 5,050 of those. So work out each stretch once and keep its answer in a table.

The table reads the choice from the other end, at the last letter. It is the same idea in a mirror:

- **Its own turn:** the count for the stretch without it, plus 1.
- **An earlier, equal letter's turn runs on to it.** If that letter is at place `k`, add the count from `i` to `k` and the count for the letters between `k` and `j`. The last letter itself adds nothing.

Every stretch this needs starts later, or starts at the same place and ends sooner. So fill the rows from the bottom up, and each row from left to right.

The picture below fills the table for `asana`. Watch the blue and orange cells, which are always filled before they are read. The last step has two earlier letters to share with, and it matters which one we take.

<figure data-figure="stretches"></figure>

Filling a table of stretches from smaller ones like this is called interval dynamic programming.

### Why it is correct

Making a turn longer costs nothing, and later turns can cover what it spoils. So the letter at `k` and the last letter share one turn, and the letters between are printed after it, on top. The two counts can simply be added.

Nothing is missed either. In a best plan, the last letter's turn either shows at an earlier place in the stretch or it doesn't. If it does, take the nearest such place as `k`. If it doesn't, that turn printed only the last letter. We try both cases, with every `k`.

Sharing only between the two ends of a stretch is the usual mistake. On `asana`, the ends share a turn and `san` costs 3 more, which makes 4. The middle `a` gives 3. Always taking the nearest equal letter fails too: `cabcbac` takes 4 turns, and that rule gives 5.

### Cost

There are about `n²/2` stretches, and each looks at up to `n` earlier places. That is O(n³) time, under 200,000 looks for 100 letters. The table takes O(n²) space.
