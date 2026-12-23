def largest_divisible_subset(nums: list[int]) -> list[int]:
    # Wrong on purpose: after sorting, take each value the last taken value divides, and never look back.
    values = sorted(nums)
    chain: list[int] = []
    for x in values:
        if not chain or x % chain[-1] == 0:
            chain.append(x)
    return chain
