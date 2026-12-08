def alice_wins(stones: list[int]) -> bool:
    # Wrong on purpose: with an odd number of multiples of 3, a size gap of 2 is taken as enough.
    counts = [0, 0, 0]
    for value in stones:
        counts[value % 3] += 1
    zeros, ones, twos = counts
    if zeros % 2 == 0:
        return ones >= 1 and twos >= 1
    return abs(ones - twos) >= 2
