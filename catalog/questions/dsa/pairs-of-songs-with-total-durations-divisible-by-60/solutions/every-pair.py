def num_pairs_divisible_by60(time: list[int]) -> int:
    total = 0
    for i in range(len(time) - 1):
        for j in range(i + 1, len(time)):
            combined = time[i] + time[j]
            over = combined % 60  # seconds past the last whole minute
            if over == 0:
                total += 1
    return total
