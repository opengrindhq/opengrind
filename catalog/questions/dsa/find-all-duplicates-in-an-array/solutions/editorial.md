## Compare every pair

Take each number and compare it with every number after it. Each match is a repeat. A value that shows up twice has exactly one matching pair, so it is reported once. The method is correct, but it checks about n × n / 2 pairs, so the time is O(n^2). It uses O(1) extra space.

## Remember what was seen

Walk the list once and keep a set of the numbers seen so far. When a number is already in the set, add it to the answer. Each number is looked at once, so the time is O(n). The set holds every distinct number, so the space is O(n).

## Mark each spot with a sign

Every number is between 1 and n, so the number x names the spot at position x minus one. Walk the list in order. For each number x, look at the spot it names. If that spot is already negative, x has been seen before, so report it. Otherwise make the spot negative. The sign is the mark, and the absolute value still gives the number that was stored there. Each step does a fixed amount of work, so the time is O(n) and the extra space is O(1).

Take the list 5, 3, 5, 1, 2, 4, 2. The first 5 marks spot 5 (the fifth position) as negative. The 3 marks the third spot. The second 5 finds that spot already negative, so 5 is reported. The 1, 2 and 4 each mark their spots. The second 2 finds the spot for 2 already negative, so 2 is reported. The answer is 5 and 2.
