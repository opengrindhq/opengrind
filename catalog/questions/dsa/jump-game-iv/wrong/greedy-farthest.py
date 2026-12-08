def min_jumps(arr: list[int]) -> int:
    # Wrong on purpose: always takes the farthest index with the same value, or else steps right.
    n = len(arr)
    i, steps = 0, 0
    while i != n - 1:
        later = [j for j in range(i + 1, n) if arr[j] == arr[i]]
        i = max(later) if later else i + 1
        steps += 1
    return steps
