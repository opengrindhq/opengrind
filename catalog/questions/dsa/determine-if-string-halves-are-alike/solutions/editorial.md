## Count vowels in each half

Cut the string at its middle. Walk the letters once, left to right. A letter that is a vowel, in either case, adds one to the first half's count while the walk is before the middle, and to the second half's count after it. The two halves are alike when the two counts are equal.

Only the counts matter, not which vowels they are. So two counters are enough, and there is no need to store the letters.

On the first example, `abcdefgh`, the first half is `abcd` and holds one vowel, `a`. The second half is `efgh` and holds one vowel, `e`. The counts match, so the answer is true.

Time is O(n), one step per letter. Space is O(1), just two counters.

Count the middle carefully. The string has an even length, so the first half is the first `n / 2` letters exactly. A cut one letter early moves a vowel to the wrong side and can flip the answer.
