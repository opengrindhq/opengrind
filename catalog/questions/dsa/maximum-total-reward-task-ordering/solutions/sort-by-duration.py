def max_total_reward(durations: list[int], deadlines: list[int]) -> int:
    total = sum(deadlines)
    elapsed = 0
    for d in sorted(durations):
        elapsed += d
        total -= elapsed
    return total
