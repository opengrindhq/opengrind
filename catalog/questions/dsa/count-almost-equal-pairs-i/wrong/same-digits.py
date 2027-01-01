def count_pairs(nums: list[int]) -> int:
    # Wrong on purpose: treats any two numbers with the same digits as almost equal, however many swaps that takes.
    keys = ["".join(sorted(str(x))) for x in nums]
    count = 0
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            if keys[i] == keys[j]:
                count += 1
    return count
