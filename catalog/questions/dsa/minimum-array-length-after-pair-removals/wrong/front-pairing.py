def min_length_after_removals(nums: list[int]) -> int:
    # Wrong on purpose: always removes the first number with the next one that differs from it.
    rest = list(nums)
    while True:
        for j in range(1, len(rest)):
            if rest[j] != rest[0]:
                del rest[j]
                del rest[0]
                break
        else:
            return len(rest)
