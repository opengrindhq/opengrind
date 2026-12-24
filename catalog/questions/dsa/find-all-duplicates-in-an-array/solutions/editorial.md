To spot a repeat, you must remember what you have already seen. The hard part is that you have no room to write it down: only constant extra space is allowed.

## Compare every pair

The simplest plan remembers nothing. Take each number and compare it with every number after it. A match means the number appears twice.

Looking only at later numbers matters. Each repeated number then has exactly one matching pair, so it is added once. In the picture below, watch how much of the grid gets filled.

<figure data-figure="every-pair"></figure>

### Cost

A list of `n` numbers has `n × (n - 1) / 2` pairs, so this takes O(n²) time. For 100,000 numbers that is about 5 billion checks. It uses O(1) extra space.

## Remember what was seen

The first plan searches the list again and again for the same kind of answer: did this number come before? A set can answer that in one lookup. A set is a collection that holds each item once and quickly tells you if an item is there.

Walk the list once. If the set already holds the number, add it to the answer. Otherwise put it in the set. In the picture below, watch the set grow.

<figure data-figure="seen-set"></figure>

### Cost

Each number costs one lookup, so this takes O(n) time on average. When every number is different, the set ends up holding all of them. That is O(n) extra space, which the question does not allow.

## Mark each spot with a sign

The set stores one fact for each number from 1 to `n`: seen, or not yet. The list has exactly `n` positions, one for each of those numbers. So the list can store those facts itself.

Give the number `x` the spot at index `x - 1`. When you read `x`, go to its spot and make the value there negative. The minus sign is the mark, and it means "`x` was seen". If the spot is already negative, `x` came earlier, so add it to the answer.

A marked spot still holds a number you may not have read yet. That number is safe: ignore the minus sign, by taking the absolute value, and you have it back.

In the picture below, follow the arrow from each number to its spot. Blue spots are marked.

<figure data-figure="mark-the-spot"></figure>

This way of using a list's own positions as the record is called **index marking**.

### Why it's correct

Only `x` can mark the spot of `x`, because each number has its own spot. All the numbers start positive, so a minus sign there can only mean that `x` was read before. No number appears three times, so each repeat is added exactly once, at its second copy.

### The mark must keep the value

The mark must negate the number stored in the spot. A close mistake is to write minus the number you just read. The picture below runs that version on `nums = [2, 1]`, where nothing repeats.

<figure data-figure="wrong-mark"></figure>

Two more slips are easy to make:

- Using `x` itself as the index. On `nums = [3, 3, 1]`, the number 3 then points past the end of the list.
- Forgetting the absolute value. On `nums = [2, 4, 1, 3, 4, 2]`, Python reports the first 4 as -4. Other languages read outside the list.

### Cost

The loop reads each number once and does a fixed amount of work for it, so this takes O(n) time. It stores only a few variables besides the answer, so it uses O(1) extra space. The price is that `nums` is changed. If the caller needs it back, one more pass that takes absolute values restores it.
