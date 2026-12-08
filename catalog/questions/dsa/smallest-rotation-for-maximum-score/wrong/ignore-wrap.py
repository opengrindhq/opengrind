def best_rotation(nums: list[int]) -> int:
    # Wrong on purpose: a run of spoiled rotations that wraps past the end is dropped.
    n = len(nums)
    marks = [0] * (n + 1)
    for i, value in enumerate(nums):
        if value == 0:
            continue
        start = (i - value + 1) % n
        if start <= i:
            marks[start] += 1
            marks[i + 1] -= 1
    spoiled, best_k, fewest = 0, 0, None
    for k in range(n):
        spoiled += marks[k]
        if fewest is None or spoiled < fewest:
            best_k, fewest = k, spoiled
    return best_k
