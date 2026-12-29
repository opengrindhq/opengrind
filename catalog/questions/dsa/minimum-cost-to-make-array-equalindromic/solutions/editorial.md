## Try every palindrome below the limit

Every number pays its distance to one shared palindrome, and we don't know which palindrome keeps the bill small. There are many to choose from, and most numbers are not palindromes.

The simplest way is to try them all. For each palindrome below 10^9, add up the distances and keep the least total. To list the palindromes, count through their front halves and mirror each one: 12 gives 121 and 1221.

The picture below shows a few of those bills for the first example.

<figure data-figure="every-palindrome"></figure>

No palindrome is skipped, so the answer is right. But there are many. Each of the 9,999 front halves of one to four digits gives two palindromes. Each of the 90,000 with five digits gives one. That makes 109,998, and each needs a pass over the array. With 100,000 numbers that is about 11 billion distances. In general it is O(P × n) time for P palindromes, and O(1) extra space. Almost all of that work goes to palindromes far from the numbers.

## Start at the middle number and check the nearest palindromes

Set the palindrome rule aside first. If any shared value were allowed, which one would cost least?

Move the shared value one step to the right. Every number ahead of it pays 1 less, and every number at or behind it pays 1 more. So the total falls while more numbers are ahead, and rises once more are behind. The turn comes at the middle of the sorted numbers, called the **median**.

The picture below shows the total for each shared value. Watch which numbers are ahead and which are behind.

<figure data-figure="valley"></figure>

That shape settles the palindromes too. Walking away from the median, on either side, the total never gets smaller. So on each side, the nearest palindrome is as good as any. Only two can win: the nearest one at or below the median, and the nearest one above it.

### Finding the two neighbours

The front half of a palindrome fixes the rest. So take the front half of the median, and also the halves one less and one more. Mirror all three.

<figure data-figure="near"></figure>

The median's own half gives a palindrome on one side of it, or the median itself. The half next to it gives the neighbour on the other side.

One case is left: the neighbour may have fewer digits. Below 100 comes 99. But the front half of 100 is 10, and one less is 9, which mirrors to just 9. So the code also adds the largest palindrome that is one digit shorter. For safety it adds the two palindromes where the next length begins, such as 999 and 1001, and drops anything outside 1 to 10^9 − 1.

### Comparing them

That makes at most six candidates. The code doesn't work out which two are the neighbours. It adds up the bill for each and keeps the least, since the extra ones can only cost the same or more.

<figure data-figure="compare"></figure>

### Near misses

Checking only the palindrome below the median returns 122 on the first example, but 202, just above, costs 119.

Taking only the nearer of the two also fails. On `[199, 175, 198]` the median is 198. The palindrome 202 is 4 away and costs 34. The palindrome 191 is 7 away and costs 31, because 175 sits on its side.

With an even count there are two middle numbers. The total is flat between them, so starting from either one works.

### Cost

Sorting takes O(n log n) time. The six bills take one pass over the array each, so sorting is the largest part. The sorted copy takes O(n) space. The total can reach about 10^14, so it needs a 64-bit integer.
