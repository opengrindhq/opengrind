def max_jump(stones: list[int]) -> int:
    longest = stones[1] - stones[0]  # with two stones, this is the only jump
    for i in range(2, len(stones)):
        # Only one trip can land on stones[i - 1]; the other has to jump over it.
        jump = stones[i] - stones[i - 2]
        longest = max(longest, jump)
    return longest
