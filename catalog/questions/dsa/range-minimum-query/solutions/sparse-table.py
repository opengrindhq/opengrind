def range_min(finish_times: list[int], queries: list[list[int]]) -> list[int]:
    n = len(finish_times)
    table = [finish_times[:]]  # table[k][i] is the smallest of the 2^k values from index i
    size = 2
    while size <= n:
        half = size // 2
        prev = table[-1]
        row = []
        table.append(row)
        for i in range(n - size + 1):
            first = prev[i]  # the block's first half
            second = prev[i + half]  # its second half
            row.append(min(first, second))
        size *= 2
    answers = []
    for left, right in queries:
        length = right - left + 1
        k = length.bit_length() - 1
        size = 1 << k  # the largest power of two that fits
        start = right - size + 1  # the second block ends at right
        front = table[k][left]
        back = table[k][start]
        answers.append(min(front, back))
    return answers
