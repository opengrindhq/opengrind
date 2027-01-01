## Count the steps both ways

Typing a letter always takes one second. Only the moves between letters can be saved. The letters sit in a circle, so there are two ways to reach each one. We have to find out which is shorter.

The simplest way is to count. From the pointer's letter, step clockwise until you reach the next letter. Go back and count again, counterclockwise. Keep the smaller count, and add one second for typing. The pointer is now on that letter, so the next count starts there.

The picture below types the fourth example, "buzzed". The line in it is the circle cut open, so `a` stands at both ends. Watch the two counts under each letter: which one is smaller changes as we go.

<figure data-figure="count-both"></figure>

Each letter needs up to 26 steps of counting, so this takes O(26 · n) time for a word of `n` letters. It uses O(1) space. That is fast enough here. But look at the two counts again. Whenever the pointer has to move, they add up to 26, so counting both is more work than we need.

## Take the shorter way round for each letter

The two ways to a letter make one full circle together. The circle has 26 steps. So if one way takes `gap` steps, the other takes `26 - gap`.

And one way needs no counting. Number the letters from `a = 0` to `z = 25`. The difference between two numbers is the straight way along the alphabet:

- `gap = abs(target - pos)`
- `other = 26 - gap`

Add the smaller of the two, plus one second for typing. Then set `pos` to the letter just typed.

The picture below types the same word. On the line, blue is the straight way and orange is the way across `z` and `a`.

<figure data-figure="one-subtraction"></figure>

### Why it's correct

Could a longer move now save time later? No. Both ways end on the same letter, so the rest of the word costs the same after either one. The shorter move is always safe. Turning back halfway only adds steps.

Taking the best choice at each step, without looking ahead, is called a greedy approach. It works here because the choice leaves nothing behind but the seconds spent.

When both ways take 13 steps, as from `a` to `n`, either one will do.

### The trap

It is easy to use `gap` alone and forget the other way. The picture below does that on the word "az".

<figure data-figure="straight-only"></figure>

It walks 25 letters to reach `z`, which was one step away. It returns 27, and the answer is 3.

### Cost

Each letter takes one subtraction and one comparison, so the time is O(n). We store only the pointer's place and the total, so the space is O(1).
