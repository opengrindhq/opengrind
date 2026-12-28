def count_of_peaks(nums: list[int], queries: list[list[int]]) -> list[int]:
    values = list(nums)
    answer = []
    for kind, a, b in queries:
        if kind == 1:
            count = 0
            # Only indices strictly inside the range have both neighbours in it.
            for i in range(a + 1, b):
                before, here, after = values[i - 1], values[i], values[i + 1]
                found = 1 if before < here > after else 0
                count += found
            answer.append(count)
        else:
            values[a] = b
    return answer
