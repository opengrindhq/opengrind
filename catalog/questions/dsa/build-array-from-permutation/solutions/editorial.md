## Scan for each index

For each position `i`, read the value `nums[i]`, then walk the array from the front until you reach that index. The value there is `nums[nums[i]]`, so add it to the answer.

Each position costs up to `n` steps of scanning, so this is O(n²) time and O(n) space for the answer. It is correct, and with `n` at most 1000 it runs well within the limit.

## Look up each index

The scan is not needed. Each answer is one direct lookup, `nums[nums[i]]`, so read it straight away. The answers go into a new array, so every lookup reads an original value.

This is O(n) time and O(n) space for the new array.

## Encode both values in each slot

To use no extra array, each slot needs to hold two numbers: its own original value and its answer. Since every value is below `n`, add `n` times the answer to each slot. Reading a slot with `% n` gives back its original value, even after it has been encoded. After every slot is encoded, divide each slot by `n` to keep the answer.

This is O(n) time and O(1) extra space.

On the first example, `nums = [3, 1, 0, 2]` with `n = 4`:

- Position 0: `nums[3]` is 2, so slot 0 becomes `3 + 4 × 2 = 11`.
- Position 1: `nums[1]` is 1, so slot 1 becomes `1 + 4 × 1 = 5`.
- Position 2: `nums[0]` is 3, so slot 2 becomes `0 + 4 × 3 = 12`.
- Position 3: `nums[2]` is 0, so slot 3 becomes `2 + 4 × 0 = 2`.
- Dividing each slot by 4 gives `2, 1, 3, 0`, which is the answer.
