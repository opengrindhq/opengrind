## Build a number from every three positions

Three digits make a number, but which three? Many picks are no use. They start with a zero, end in an odd digit, or repeat a number we already have.

The simplest way is to try them all. Pick one position for the hundreds, another for the tens and a third for the ones. Skip the pick if two of the positions are the same. Keep the number if it is even and at least 100.

The picture below runs this on `digits = [8, 8, 0]`. Watch the two 8s swap places and make the same number again.

<figure data-figure="every-triple"></figure>

Six picks gave only two numbers, 808 and 880. Keeping them in a set drops the repeats. Sorting the set at the end gives the order we need.

This is correct, because every pick is tried. Using three different positions also means no digit is used too often. But 100 digits give 970,200 picks, and at most 450 different answers. That is O(n³) time. The set never holds more than 450 numbers, so the space is O(1).

## Check each even candidate against the digit tally

Turn the question round. There are only 450 even three-digit numbers, from 100 to 998. So take each of those numbers and ask whether the list can build it.

A number is easy to split into its three digits. The question is what to check.

### Count the copies

A tempting check is whether each digit appears somewhere in the list. That is not enough. With `digits = [8, 8, 0]` it keeps 800, which needs two 0s when the list has one. It also keeps 888, which needs three 8s when the list has two.

So count how many times each digit appears in the list. This is often called a frequency count, or a tally. For each candidate, count its own digits too. The list can build the number when no digit is needed more often than the list has it.

The picture below does this on the same list. The top row holds the list's counts. Compare each row below with it, one column at a time.

<figure data-figure="count-check"></figure>

The code tests all 450 numbers. The picture shows six, and its sentences cover the ones in between. Only 808 and 880 fit, the same answer as before.

### Why it's correct

Every valid answer is an even number from 100 to 998, so the loop meets each one exactly once. If the list has enough copies of every digit, those copies can be placed in the order the number needs. If one digit is short, no order can help.

Starting at 100 rules out a leading zero. Stepping by 2 keeps every candidate even. The loop also goes upward, so the answers come out sorted and never repeat.

### Cost

Counting the list takes one pass, which is O(n). Then there are always 450 candidates, and each compares ten counts. That part doesn't grow with the list, so the total is O(n) time. The counts hold ten numbers and the answer at most 450, so the space is O(1).
