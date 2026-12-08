## Spell each group of three digits

Split the number into blocks of three digits from the right: the ones block, the thousands block, the millions block and the billions block. Spell each block that is not zero, followed by its scale word. A zero block adds nothing, so `1000000` never picks up a stray "Thousand".

Spelling one block from 0 to 999 takes three parts. The hundreds digit gives "One" to "Nine" and then "Hundred". The last two digits are a teen (10 to 19, each with its own word), a ten (20, 30 and so on, then a units word if the units are not zero), or a single unit.

Walk through `1005`. Its blocks are 1 (thousands) and 005 (ones). The thousands block is 1, so it gives "One Thousand". The ones block is 5, so it gives "Five". Joined: "One Thousand Five".

The number `580` has one block. The hundreds digit 5 gives "Five Hundred", and the last two digits 80 give "Eighty", so the answer is "Five Hundred Eighty". Zero is the one special case, and it is spelled "Zero".

Time is O(1) and space is O(1). The input has at most ten digits, so there are at most three scale words and a fixed amount of work for each block. A brute force does not exist here; the whole job is the fixed set of blocks.
