def max_total_reward(reward_values: list[int]) -> int:
    # Wrong on purpose: take every reward that beats the total, smallest first, and never skip one.
    total = 0
    for v in sorted(reward_values):
        if v > total:
            total += v
    return total
