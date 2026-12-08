def max_total_reward(reward_values: list[int]) -> int:
    reachable = 1  # bit t is set when a total of t can be reached; the total starts at 0
    for value in sorted(reward_values):
        # A total can take this value only when it is below the value.
        below = reachable & ((1 << value) - 1)
        reachable |= below << value
    return reachable.bit_length() - 1
