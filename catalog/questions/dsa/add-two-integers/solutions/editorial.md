## Add them with the operator

The total of two integers is what addition gives. Addition handles every sign at once: a negative input moves the total down, a positive input moves it up, and zero changes nothing. So the function returns `num1 + num2` with no special cases.

Take the second example, `num1 = -6` and `num2 = 2`. Start at minus 6 and move up 2 steps, and you land on minus 4. The operator gives the same answer, `-6 + 2 = -4`.

The work is one addition, so the time is O(1). Nothing is stored beyond the result, so the space is O(1).

A tempting shortcut is to add the sizes of the two numbers and ignore their signs. That is right only when both numbers are zero or positive. With `-7` and `3`, it gives 10 instead of -4, and with `-5` and `-2` it gives 7 instead of -7.
