def alice_wins(stones: list[int]) -> bool:
    # Wrong on purpose: applies the gap rule every time, without looking at the number of multiples of 3.
    counts = [0, 0, 0]
    for value in stones:
        counts[value % 3] += 1
    return abs(counts[1] - counts[2]) > 2
