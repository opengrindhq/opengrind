## Count as the sheets arrive

The correct answer to a question keeps moving. An option can lead now and trail ten sheets later, and each sheet is judged only by the moment it was added.

The plain way is to start over each time. When a sheet arrives, read every sheet so far, count the options, find the correct answers, and score the new sheet. With 2,000 sheets of 100 questions, that reads about 200 million answers. Almost all of them were already counted one sheet earlier.

So keep the counts. For each question, store how often each of the four options was chosen. A new sheet adds one to a single count per question it answers. No earlier sheet has to be read again.

Counts alone don't settle a tie. For that we also store, for each option, the last sheet that chose it. Among the options with the highest count, the one with the latest sheet is correct.

The picture below follows one question through six sheets, on the last example. Watch the second sheet, where two options are level.

<figure data-figure="one-question"></figure>

The option just picked always has the box furthest to the right. So whenever it is level with the leader, it wins the tie.

Now the same thing for every question at once. The picture below runs the first example. Each step adds a whole sheet to the counts, then compares the sheet with the correct options.

<figure data-figure="every-question"></figure>

### Why it's correct

After a sheet is added, each count equals what a full recount would give, because every choice so far was added exactly once. A question the sheet skips has the same counts and the same last sheets as before, so its correct answer can't have moved. Every other question picks its correct answer again, by highest count and then latest sheet. That is the rule in the question.

The order inside a step matters. The new sheet's own choices must be counted before it is scored. Score first, and the very first sheet finds no correct answers and gets 0.

### The trap: ties

Taking the first option with the highest count looks harmless. It gives every tie to the smaller option number. The picture below runs that version on the same six sheets.

<figure data-figure="smaller-wins"></figure>

The second sheet picks 3, which is level with 2 and newer, yet it scores 0. The last sheet also makes a tie, and there the smaller option happens to be the newer one. So a test with only that kind of tie would not catch the slip.

### Cost

Each answer updates one count and compares four options, which is constant work. For `M` sheets and `N` questions that is O(M × N) time, the same as reading the input once. Each question keeps four counts and four sheet numbers, so the extra space is O(N), besides the scores we return.
