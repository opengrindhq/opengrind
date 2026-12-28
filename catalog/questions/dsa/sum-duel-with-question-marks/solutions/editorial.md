## Play out every line of moves

A digit that looks good can still lose, because the other player answers it. So we can't judge a move by the sums it leaves now. We have to know who wins after it.

The direct way is to try everything. For each `?` and each digit, write it in and ask who wins from the new string. A player needs only one move that wins for them.

The picture below does this for `7?5?`. Each step tries one digit for Alice in the first half, then Bob's replies. Watch where the red cell lands.

<figure data-figure="every-reply"></figure>

Each row has at most one red cell, because only one digit can make the sums equal. Alice wins by pushing that digit past 9.

A player stops at the first move that wins, so no skipped move can change the answer. But each `?` can be open or hold any of ten digits. With `q` question marks and `n` characters, that is up to 11^q strings. Each one tries up to `10q` moves and copies `n` characters a time. So this takes O(11^q · q · n) time and O(11^q · n) space. A dozen question marks are already too many.

## Play one game with the best moves

What matters is how far one digit can move the sums. Count each `?` as 4.5, the middle of 0 to 9. A real digit is then at most 4.5 away from what we counted.

Call the first half's worth minus the second half's the **lead**. When no `?` is left, the lead is the real difference of the sums. Bob wants it to end at 0.

First, take an odd number of question marks. Alice makes the last move. At most one digit makes the sums equal, so she writes another one and wins.

With an even number, Bob makes the last move. The picture below plays `5?4???`, where the lead starts at 0.

<figure data-figure="bob-answers"></figure>

Bob can undo any digit `d`. In the other half he writes `d` too. In the same half he writes `9 - d`. **A lead of 0 comes back to 0 after each of his moves**, so the game ends there and he wins.

Now take a lead that isn't 0, as in `7?5?`.

<figure data-figure="alice-keeps-away"></figure>

Alice pushes the lead 4.5 further from 0 each time. Bob can take back 4.5 at most. So it never reaches 0, and she wins.

That covers every case, and one pass and one game are enough. This takes O(n) time, and O(n) space for the board and the list of leads.

## Check the balance of the sums and the question marks

The game always ends the way its starting lead says, so we don't have to play it. Bob wins exactly when the number of question marks is even and the lead starts at 0.

The lead is 0 when the first half's extra digits make up for the second half's extra question marks:

`left_sum - right_sum = 4.5 × (right_marks - left_marks)`

Double both sides and every number is whole. The picture below fills in the four numbers for `5?4???`, then compares the two sides.

<figure data-figure="two-sides"></figure>

### The sign that is easy to flip

The sums are first minus second, and the counts are second minus first. On `90??` the first half has 9 more in digits, and the second half has two more question marks. The two sides are 18 and 18, so Bob wins. Take the counts the other way round and you compare 18 with -18, which gives the win to Alice.

### Cost

One pass over the string fills in four numbers. That is O(n) time and O(1) space.
