def all_unique_in_ranges(nums: list[int], queries: list[list[int]]) -> list[bool]:
    n = len(nums)
    last = {}
    prev = [-1] * n
    for i, v in enumerate(nums):
        prev[i] = last.get(v, -1)
        last[v] = i
    table = [prev]
    k = 1
    while (1 << k) <= n:
        half = 1 << (k - 1)
        row = table[-1]
        table.append([max(row[i], row[i + half]) for i in range(n - (1 << k) + 1)])
        k += 1
    answers = []
    for l, r in queries:
        length = r - l + 1
        j = length.bit_length() - 1
        top = max(table[j][l], table[j][r - (1 << j) + 1])
        answers.append(top < l)
    return answers
