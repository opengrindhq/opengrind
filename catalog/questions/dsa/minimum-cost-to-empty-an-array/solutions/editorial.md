## Try every round

The hard part is that the cheapest round now can cost you later. A round removes two of the first three elements, so it leaves one of them. It costs least to leave the largest. But that element still has to go some day, and you pay for it then.

The picture below follows that rule on `[1, 3, 7, 8, 2]`. Watch 7 and 8 get paid for in separate rounds.

<figure data-figure="cheap-first"></figure>

Always leaving the smallest fails too. On the same array it pays 7, then 8, then 1, which is 16. The least is 13.

So try all three choices. Pay for the round, empty what is left the same way, and keep the smallest total. One or two elements go together, for the larger.

In the next picture, each line shows the two elements a round removes. Each box shows an array and, once it is known, its least total. Watch the lone 8 and the lone 2 come back in every branch.

<figure data-figure="every-round"></figure>

This is correct, because no choice is skipped. But every round multiplies the branches by three, and an array of `n` elements takes about `n / 2` rounds. That is O(3^(n/2)) time. Each call holds its own copy of the array, so space is O(n²).

## Track the carried element and the position

Look at the boxes in that tree. Each is one element left behind, then an untouched end of the original array. It can't be anything else, because a round leaves exactly one of the first three.

So two numbers describe any situation: which element was left behind, and where the untouched ones start. The least total from there doesn't depend on the rounds before. Solve each situation once and store it. This is dynamic programming.

There are three cases for an element left behind:

- **Nothing is untouched.** It goes alone and costs itself.
- **One is untouched.** Both go together, for the larger.
- **Two or more are untouched.** Leave one of the first three, pay the larger of the other two, and add the stored total for what remains.

The first round has nothing left behind, so its three elements are all untouched ones.

The picture below fills the boxes from the bottom row up. Each step works out a whole row and explains the purple box. The blue and orange boxes are the ones it reads, and orange is the one it takes.

<figure data-figure="boxes"></figure>

The answer, 13, is in the top row. It leaves 7 and pays 3. From there it leaves 2, pays 8, and then pays 2.

This example's rounds only ever reach the rows "8, 2" and "nothing". The code fills the other rows as well, which keeps the loop simple.

### Why nothing is missed

Each box compares every choice its round has. The boxes it reads are in lower rows, so they are already final. That makes each box the true least, all the way up to the whole array.

The element left behind may be an old one. It can wait in front for several rounds, so leaving it again must stay a choice. Without that choice, `[1, 2, 3, 4, 5]` gives 11, and the answer is 9.

### Cost

There are about n² / 2 boxes, and each compares three totals. That is O(n²) time, about half a million boxes for 1,000 elements. Keeping them all takes O(n²) space. A row only reads the rows two and three below it, so keeping the last three rows would cut that to O(n).
