def longest_nondecreasing_length(nums: list[int]) -> int:
    n = len(nums)
    prefix = [0] * (n + 1)  # prefix[i]: the sum of the first i numbers
    for i, value in enumerate(nums):
        prefix[i + 1] = prefix[i] + value
    blocks = [0] * (n + 1)  # blocks[i]: the most blocks the first i numbers can form
    last = [0] * (n + 1)  # last[i]: the smallest last block that goes with it
    for i in range(1, n + 1):
        cut = 0  # where the best last block starts
        for j in range(i):  # the last block runs from cut j to cut i
            block = prefix[i] - prefix[j]
            if block < last[j]:
                continue  # smaller than the block before it
            if blocks[j] > blocks[cut] or (blocks[j] == blocks[cut] and prefix[j] > prefix[cut]):
                cut = j
        blocks[i] = blocks[cut] + 1
        last[i] = prefix[i] - prefix[cut]
    return blocks[n]
