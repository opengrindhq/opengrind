## Count the words, then pair them

Count how many times each word appears. Then go through the distinct words and sort them into three kinds.

A word that is not a palindrome pairs with its reverse. If "ab" appears three times and "ba" twice, two pairs can be used, one "ab" with one "ba" each time. Each pair gives four letters, so add four for every pair, counting the two words once so the pair is not counted twice.

A palindrome word, such as "bb", pairs with copies of itself. Every two copies make one pair, worth four letters. If the count is odd, one copy is left over. Only one leftover palindrome word can sit in the middle of the finished string, and it adds two letters. Leftovers of other words cannot join.

Walk through example 2, with the words "ab", "ba", "ab", "bb", "cd". The word "ab" appears twice and "ba" once, so one pair is made, worth four letters. The word "bb" appears once, so it is left over and can sit in the middle for two letters. The word "cd" has no reverse in the list. The total is 4 + 2 = 6, from the palindrome "abbbba".

Complexity: one pass to count and one pass over the distinct words, so O(n) time and O(n) space for the counts.
