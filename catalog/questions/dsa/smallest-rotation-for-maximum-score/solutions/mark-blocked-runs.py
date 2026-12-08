def best_rotation(nums: list[int]) -> int:
    n = len(nums)
    # marks[k] changes how many entries are spoiled from rotation k-1 to rotation k.
    marks = [0] * (n + 1)
    for i, value in enumerate(nums):
        if value == 0:
            continue
        # The spoiled rotations are the value rotations ending at i, counted around the ring.
        start = (i - value + 1) % n
        if start <= i:
            marks[start] += 1
            marks[i + 1] -= 1
        else:
            marks[start] += 1
            marks[n] -= 1
            marks[0] += 1
            marks[i + 1] -= 1
    spoiled, best_k, fewest = 0, 0, None
    for k in range(n):
        spoiled += marks[k]
        if fewest is None or spoiled < fewest:
            best_k, fewest = k, spoiled
    return best_k
