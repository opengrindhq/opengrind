Each participant fills in one answer sheet covering `N` questions. Every answer is `1`, `2`, `3` or `4`, or `0` if the question was skipped. The sheets are added one at a time, in the order given.

After each sheet is added, every question has a **correct answer**: the option chosen most often in all the sheets added so far, this one included. A skip is not a choice. If several options are tied for most often, the correct answer is the one of them that was chosen most recently. A question nobody has answered yet has no correct answer.

A sheet's **score** is the number of its answers that equal the correct answer at the moment the sheet is added. A skipped question never scores, and later sheets never change a score already given.

Return the score of every sheet, in the order the sheets are given.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(sheets) <= 2000`, the number of participants
- `1 <= len(sheets[0]) <= 100`, the number of questions; every sheet has that same length
- `0 <= sheets[i][j] <= 4` for every answer
