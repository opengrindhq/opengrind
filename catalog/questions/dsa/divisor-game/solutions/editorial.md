## Fill a table of wins

A number can have many divisors, so a game can go many ways. Playing out every one is slow. But who wins depends only on the number on the board, not on how we got there.

Look at the smallest number first. A player who faces 1 has nothing to take, so they lose. Every other number can only lead to smaller ones. So if we decide the numbers in order, every number a move can leave is already decided.

A number wins if some move leaves a number that loses for the other player. If every move leaves a number that wins for them, it loses. One good move is enough to win, but a loss means checking every move.

Step through the picture, which decides the numbers up to 10. The arrow shows a move and the number it leaves. Watch 9, which has two moves. Both leave a green number, so 9 loses.

<figure data-figure="smaller-first"></figure>

Storing the answers to smaller cases and building up from them is dynamic programming.

It is correct because each answer reads only finished boxes, and no useful move is skipped. Two slips break it. Taking the whole number leaves 0, which would look like a loss for the other player. That makes 5 a win, and `example-2` catches it. Marking a win when a move leaves a winning number is the other one, and `example-1` catches it.

For each number we may try every smaller number as a divisor. That is O(n²) time, about half a million checks at most for `n = 1000`. The boxes take O(n) space.

## Check whether n is even

Look at the finished row of boxes. Every even number wins and every odd number loses. If that always holds, we need no boxes at all.

It does hold. In the picture below, Alice starts on 10 and always takes 1. Bob may take anything the rules allow. Read each column down, and watch what kind of number each player faces.

<figure data-figure="never-stuck"></figure>

**From an even number, you can always leave an odd one.** Take 1.

**From an odd number, you can only leave an even one.** An odd number has only odd divisors, and odd minus odd is even.

So if Alice starts on an even number, she can give Bob an odd number every time. The board shrinks each turn, so someone gets stuck at 1. That is odd, so it is Bob. If Alice starts on an odd number, her first move must leave an even one. Now Bob takes 1 every time and Alice gets stuck. With `n = 1` she is stuck at once.

An argument like this, about odd and even alone, is called a parity argument.

Two guesses come close. "Alice wins if she can leave an even number" has it backwards. From 7 she leaves 6, and Bob wins from there. Powers of two do win, but so does every other even number, such as 6.

The answer is one check, `n % 2 == 0`. That is O(1) time and O(1) space.
