## Count the ones, then check the total

This question asks two things about each number: how many ones it has in binary, and whether that total is prime. The first is easy to mix up with something simpler, and the second looks like more work than it is.

The direct way takes each number in the range and counts its ones. Then it tests the total by trying to divide it by 2, 3, 4 and so on. That gives the right answer, but it runs a prime test for up to 10,001 numbers, and most of those tests repeat.

They repeat because so few totals are possible. The picture below asks how many ones a number up to a million can have.

<figure data-figure="most-ones"></figure>

The most is 19. So the only primes a total can equal are 2, 3, 5, 7, 11, 13, 17 and 19. Write them down once, and each prime test becomes one look in that short list. The saving in time is small, since dividing numbers this small is quick. The bigger gain is that there is no prime test left to get wrong.

The picture below runs this on the second example, `left = 20` and `right = 23`. Watch the row of primes: a number counts when its total is found there.

<figure data-figure="check-each"></figure>

To count the ones by hand, look at the last binary digit, add it to a total, then drop that digit. Repeat until 0 is left. Most languages have this built in, often under the name popcount.

The Python code keeps the primes in a set. The other three keep them in one number, `primeBits`, whose bit `k` is 1 when `k` is prime. Shifting it right by `ones` brings the bit we want to the end. Both are the same one-step look.

### Why it's correct

Every number in the range is looked at once, and its ones are really counted. The list holds every prime up to 19, and no total here is larger. So a total missing from the list is never a prime.

### Easy mistakes

A tempting shortcut is to use the number of binary digits. The picture below tries it on the same four numbers.

<figure data-figure="digits-not-ones"></figure>

All four have 5 digits, so the shortcut can't tell them apart. It returns 4, and the answer is 3. The same slip fails on 524,287 to 524,289, where it returns 1 instead of 2.

Two more slips are common:

- **Calling 1 a prime.** Every power of two has a single one, so none of them counts. With `left = 1` and `right = 1`, this slip returns 1 instead of 0.
- **Stopping before `right`.** Both ends are included. With `left = 2` and `right = 5`, a loop that leaves out 5 returns 1 instead of 2.

### Cost

Let `k` be how many numbers are in the range, and `b` how many binary digits a number has. Counting the ones takes at most `b` steps for each number, so the time is O(k · b). Here `k` is at most 10,001 and `b` at most 20, which is very little work. The list of primes never grows, so the extra space is O(1).
