def count_of_peaks(nums: list[int], queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: after an update, only the changed index is rechecked, not its neighbours.
    n = len(nums)
    values = list(nums)
    flags = [0] * n
    for i in range(1, n - 1):
        flags[i] = 1 if values[i - 1] < values[i] > values[i + 1] else 0
    answer = []
    for kind, a, b in queries:
        if kind == 1:
            answer.append(sum(flags[a + 1:b]))
        else:
            values[a] = b
            if 0 < a < n - 1:
                flags[a] = 1 if values[a - 1] < values[a] > values[a + 1] else 0
    return answer
