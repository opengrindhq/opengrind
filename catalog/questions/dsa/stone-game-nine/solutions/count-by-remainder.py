def alice_wins(stones: list[int]) -> bool:
    counts = [0, 0, 0]
    for value in stones:
        kind = value % 3
        counts[kind] += 1
    zeros, ones, twos = counts
    if zeros % 2 == 0:
        return ones >= 1 and twos >= 1
    return abs(ones - twos) > 2
