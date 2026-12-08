def range_min(finish_times: list[int], queries: list[list[int]]) -> list[int]:
    n = len(finish_times)
    table = [finish_times[:]]
    size = 1
    while 2 * size <= n:
        prev = table[-1]
        table.append([min(prev[i], prev[i + size]) for i in range(n - 2 * size + 1)])
        size *= 2
    answers = []
    for left, right in queries:
        k = (right - left + 1).bit_length() - 1
        block = table[k]
        answers.append(min(block[left], block[right - (1 << k) + 1]))
    return answers
