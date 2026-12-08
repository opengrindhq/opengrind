def max_total_reward(reward_values: list[int]) -> int:
    reach = 1  # bit s is set when a total of s can be reached
    for v in sorted(set(reward_values)):
        # Only totals below v can take v, and they land on totals below 2 * v.
        reach |= (reach & ((1 << v) - 1)) << v
    return reach.bit_length() - 1
