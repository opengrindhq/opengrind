## Cut chunks off the front

Each round changes the string the next round works on. So we can't add everything up once. We have to play the rounds in order, and get the chunks right in every one.

The direct way copies what you would do on paper. Take the first `k` characters off the front and write down their digit sum. What is left is a new, shorter string, `rest`. Do it again until `rest` is empty. The sums, joined, are the next `s`.

The picture below plays the third example, `s = "3579113"` with `k = 3`. Watch the purple boxes: they are the characters copied at each step.

<figure data-figure="cut-front"></figure>

This is correct, but most of the work is copying. With `k = 2`, a string of 100 nines gets 6,482 characters copied into `rest` over its 12 rounds. Copying the rest for every chunk makes this O(n²) time. The strings take O(n) space.

## Read each chunk where it stands

Every round does the same thing, so one loop can hold them all. Its condition is the rule itself: go on while `s` is longer than `k`.

The picture below shows the string after each round of the fourth example. Orange marks what is past the first `k` characters. Watch for the line where the length doesn't drop.

<figure data-figure="rounds"></figure>

Inside a round, nothing has to be cut off. The chunks start at positions 0, `k`, `2k` and so on. So keep a position `start`, read the `k` characters there, and jump `k` places. Following the rules step by step like this is called simulation.

The picture below walks the third example again. Watch `s`: it stays whole for the entire round, and only `start` moves.

<figure data-figure="walk"></figure>

### Why it is right

`start` visits every `k`-th position, so the chunks cover the string once, in order. The last one stops where the string stops. The sums are joined in the same order, which is exactly one round.

Two slips break it:

- **Dropping the short chunk.** On `"12345"` with `k = 2`, skipping the 5 returns `37`. The answer is `15`.
- **Keeping one digit of a sum.** On `"9999"` with `k = 2`, each pair adds up to 18. Keeping only the 8 gives `88`. The answer is `99`.

### Cost

A round reads each character of its string once. What about all the rounds together?

- **When `k` is 3 or more,** a full chunk always becomes shorter. Three nines make 27, which is two characters. So each string is a good part shorter than the last.
- **When `k` is 2,** a pair can stay two characters long, as 73 became 10. But then its digits add up to 9 less than before. Those digits start at 9 each at most, so this happens at most `n` times in total. Every other pair makes the string one character shorter, which also happens at most `n` times.

So all the rounds together read a few times `n` characters. That is O(n) time. The next string is built beside the current one, so it takes O(n) space.
