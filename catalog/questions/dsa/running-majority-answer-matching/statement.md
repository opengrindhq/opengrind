Each participant fills in one answer sheet covering `N` questions. Every answer is `1`, `2`, `3` or `4`, and `0` means the question was skipped. Sheets are processed in the order they are given.

After each sheet is added, the correct answer for each question is the option chosen most often so far, counting every sheet added so far. Skipped answers are not choices. If two or more options are tied for most often, the correct answer is the one chosen most recently, meaning the option whose latest choice is in the latest sheet. A question with no choices yet has no correct answer.

A sheet's score is the number of questions where its answer equals the correct answer at the moment that sheet has been added. A skipped question never scores.

Return the score of every sheet, in the order the sheets are given.

## Constraints

- `1 <= len(sheets) <= 2000`, the number of participants
- `1 <= len(sheets[0]) <= 100`, the number of questions; every sheet has that same length
- `0 <= sheets[i][j] <= 4` for every answer
