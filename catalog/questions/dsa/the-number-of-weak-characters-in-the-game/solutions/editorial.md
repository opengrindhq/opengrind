## Compare every pair of characters

A character can be strong on one value and still be weak. One other character has to win on both values at once, and we don't know which one that is.

The simplest way is to look. Draw each character as a dot, with attack across and defense up. A winner must be strictly further right and strictly higher. So take each character in turn, and go through the list until some other character is in that area.

The picture below does this on the fourth example. Watch the blue area: a dot inside it is a winner, and a dot on its edge only ties.

<figure data-figure="every-pair"></figure>

This is correct, because a character is called not weak only after the whole list has been checked. Stopping at the first winner also counts each weak character once.

But a character with no winner costs a full pass over the list. With 100,000 characters that can reach 10 billion comparisons. That is O(n²) time and O(1) space, which is too slow.

## Sort by attack, then sweep from the strongest with a running maximum

Two conditions make the search slow. We can settle one of them with the order we take the characters in.

Take them from the highest attack to the lowest. Everyone with more attack than the current character has then already been passed. Only defense is left to compare, and only the highest defense passed matters. If that one isn't above the current defense, no other is.

So sort by attack, walk from the highest end, and keep one number: the best defense passed. A character is weak when its defense is below that number.

### Equal attacks

One case can still go wrong. The best defense may belong to a character with the same attack, and that is a tie, not a win. The picture below meets the higher defense first, on `[[2, 2], [2, 5]]`.

<figure data-figure="equal-attack"></figure>

The fix is in the sort. Among equal attacks, the walk should meet the lower defense first. We walk from the end of the list, so equal attacks are sorted with the higher defense first. Then nobody passed with the same attack has a defense above the current one.

### The whole walk

The picture below runs it on the fourth example. The blue area covers everything still to come that is below the best defense passed. Watch where each new dot falls. Strictly inside means weak, and on the top edge means a tie.

<figure data-figure="sweep"></figure>

### Why it is right

Suppose the best defense passed is above the current defense. It can't come from an equal attack, because of the tie order. So it comes from a character with more attack, and that character wins on both values.

Now suppose it is not above. Every character with more attack has been passed, and none of them has a higher defense. So nobody wins on both, and the character is not weak.

The comparison must be strict. On `[[1, 5], [5, 5]]` the defenses tie, so the answer is 0. Testing with `<=` returns 1.

### Cost

Sorting takes O(n log n) time. The walk then does one comparison for each character, which is O(n), so the sort decides the total: O(n log n). The sorted copy of the list takes O(n) space.
