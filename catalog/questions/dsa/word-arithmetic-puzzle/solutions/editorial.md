## Letter weights and a digit search

One letter can sit in several places at once. Change its digit, and two or three numbers change together. So we can't settle one column and move on.

The simplest way is to try every choice of digits. For each one, build all the numbers and add them up. That is correct, because no choice is skipped. But ten letters can take ten digits in 3,628,800 ways, and each way needs up to six numbers built. Most of those choices were hopeless after two or three letters.

### What one letter is worth

Take TOE + TOE = OWE. Raise the digit of T by one, and each TOE grows by 100. So T moves the sum by 200 for each unit of its digit, whatever the other letters are.

Call that amount the letter's weight. The result counts against the words, so its letters take their place values away. The picture below reads the puzzle letter by letter. Watch O: it gains 10 twice, then loses 100.

<figure data-figure="weights"></figure>

Now the whole puzzle is one line: `200×T - 80×O - 10×W + E = 0`. We never have to build a number again. We need different digits that bring this total to zero.

### Stop when zero is out of reach

Give the letters digits one at a time and keep a running total. The letters still waiting can move that total only so far. If each of them were 9, all pushing the same way, the move would be 9 times their weights, signs ignored. When the total is further from zero than that, no digits can save it.

So put the heaviest letters first. They move the total most, and the light ones left can't repair a bad start.

The picture below runs this search. Each line of the tree gives one letter a digit. Compare the new total with the last column of the letter's row.

<figure data-figure="search"></figure>

The search makes six tries and finds T = 1, O = 2, W = 4, E = 0. That is 120 + 120 = 240. Trying every choice for four letters could mean 5,040 of them.

This is called backtracking: make a choice, go deeper, and undo it when it fails. Here a cut W frees its digit before the next one is tried. If every digit for W had failed, the search would go back up and change O.

### Why nothing is missed

A digit is skipped only when the rules forbid it: another letter has it, or it would put a 0 at the front of a longer number. A branch is cut only when even the largest possible move can't reach zero. That largest move is generous, since two letters can't both be 9. So no working choice is ever cut.

The signs matter here. O has weight -80, but it can still move the total by 720. Add up 9 times the weights with their signs, and that room disappears. A search with that smaller room says `false` for TOE + TOE = OWE.

The 0 rule has a trap too. For the words A and B with the result B, A must be 0. That is allowed, because A is a one-letter word.

### Cost

With at most ten letters, there are at most 10! full choices, so the time is O(10!) in the worst case. The cuts take away nearly all of it. On the largest random test, five words of seven letters, the search makes about 8,000 calls to prove there is no answer.

Reading the words takes one pass over their letters. The weights, the reaches, the ten used digits and the calls in progress each hold at most about ten entries. So the space is O(1).
