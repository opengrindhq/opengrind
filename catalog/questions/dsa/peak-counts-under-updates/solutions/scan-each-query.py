def count_of_peaks(nums: list[int], queries: list[list[int]]) -> list[int]:
    values = list(nums)
    answer = []
    for kind, a, b in queries:
        if kind == 1:
            count = 0
            for i in range(a + 1, b):
                if values[i - 1] < values[i] > values[i + 1]:
                    count += 1
            answer.append(count)
        else:
            values[a] = b
    return answer
