def min_length_after_removals(nums: list[int]) -> int:
    # Wrong on purpose: always pairs the front element with the first later element of a different value.
    rest = list(nums)
    while True:
        for j in range(1, len(rest)):
            if rest[j] != rest[0]:
                del rest[j]
                del rest[0]
                break
        else:
            return len(rest)
