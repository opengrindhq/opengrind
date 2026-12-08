def max_total_reward(reward_values: list[int]) -> int:
    # Wrong on purpose: take every value, smallest first, that beats the total so far.
    total = 0
    for value in sorted(reward_values):
        if value > total:
            total += value
    return total
