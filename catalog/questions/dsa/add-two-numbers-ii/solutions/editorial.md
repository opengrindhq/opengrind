## Stack the digits

Addition starts at the ones place, which is the last digit of each list. The lists give their digits from the front, so the first thing to do is reverse the order without changing the lists. A stack does that. Push each digit as you walk the list. The last digit pushed sits on top, so popping gives the digits from the ones place up.

Now add as in school. Pop one digit from each stack, add them with the carry from the step before, and keep the tens digit as the new carry. The ones digit of the sum is the next digit of the answer. Digits come out from the ones place upward, so each new one is placed at the front of the answer. The loop continues while either stack has digits or a carry is left, so a final carry becomes a new leading digit.

Walk through 45 plus 786. The stacks hold 4, 5 and 7, 8, 6, with 5 and 6 on top. Step one: 5 + 6 = 11, so the digit is 1 and the carry is 1. Step two: 4 + 8 + 1 = 13, so the digit is 3 and the carry is 1. Step three: only 7 is left, and 7 + 1 = 8, with no carry. The answer, built at its front, reads 8, 3, 1.

Complexity: each digit is pushed once and popped once, so the time is O(m + n) for lists of lengths m and n. The stacks and the answer take O(m + n) space.
