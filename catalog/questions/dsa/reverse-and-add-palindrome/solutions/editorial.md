## Step, then check the limits

Each step is easy: reverse, then add. The hard part is knowing when to stop. A palindrome may come after one addition, or never. Three things can end the process, and they must be checked in the right order.

### One reversal, two uses

Reverse the digits of the current number. If the result matches, it is a palindrome and we are done. If they differ, the reversed number is exactly what we have to add. So one reversal gives both the check and the next step.

The easy way to reverse is through text. Turn the number into a string, reverse the string, and turn it back into a number. That last part also drops leading zeros: 10 reversed is "01", and as a number it is 1.

The picture below runs the first example. Watch the two lines of digits: the loop ends when they match.

<figure data-figure="until-same"></figure>

The check comes before the addition. That way an `n` that is already a palindrome, such as 12321, is returned as it is.

### When it fails

Some numbers never get there. From 196, the 18th sum goes above 4294967295, and no palindrome came before it. So each sum has to be compared with that limit.

The comparison must come straight after the addition, before the new number is checked for a palindrome. The picture below shows why, starting from 700150000. Its third sum is above the limit, so the answer is -1. That sum also happens to be a palindrome.

<figure data-figure="over-limit"></figure>

Now leave the limit check out. The next picture runs that code on the same number.

<figure data-figure="no-line"></figure>

There is one more way to fail: 1000 additions with no palindrome. We count the additions and check the count after the palindrome check. A palindrome made by the 1000th addition still counts.

### Why it's correct

The loop does what the rules say, in their order. A number is looked at only if every sum so far is within the limit. If it is a palindrome, it is the first one, because every earlier number was checked too. If it isn't, we stop at 1000 additions or make one more.

Watch the number type in C++ and Java. An answer can be as large as 4294967295, which doesn't fit in a signed 32-bit integer. A sum that goes above the limit is larger still. A 64-bit integer holds them all.

### Cost

Each step handles at most 10 digits, and there are at most 1000 steps. Both numbers are fixed by the rules, so the time is O(1), and so is the space. In practice it is far fewer: no `n` up to 10^9 takes more than 18 additions before it ends.
