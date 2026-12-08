## Check each character once

Walk the string one character at a time, and sort each character into one of three groups. A space goes to the space count. Any other character is a letter, so lower it first, which makes one check cover both cases. If the lowered letter is a, e, i, o or u, it goes to the vowel count. Otherwise it goes to the consonant count. The answer is the three counts, in that order.

Every character is looked at once, and the work for each one is a fixed check, so the total is O(n) time. Only three counters are kept, so the space is O(1).

The rules to keep in mind are the three groups: y is a consonant, a capital vowel is still a vowel, and a space is never a consonant.

Walk through `Hello World`. H is a consonant, e is a vowel, and the two l's are consonants. The o after them is a vowel. The space is counted as a space. W is a consonant, the o after it is a vowel, and r, l and d are consonants. That gives 3 vowels (e, o, o), 7 consonants and 1 space.
