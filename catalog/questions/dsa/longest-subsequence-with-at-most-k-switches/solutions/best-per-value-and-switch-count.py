def longest_subsequence(nums: list[int], k: int) -> int:
    # best[value][j]: the longest subsequence so far that ends with this value and uses at most j switches.
    best: dict[int, list[int]] = {}
    # For each switch count j: the two best entries (length, value) under two different values.
    top = [[(0, None), (0, None)] for _ in range(k + 1)]
    answer = 0
    for x in nums:
        row = best.setdefault(x, [0] * (k + 1))
        extended = [0] * (k + 1)
        for j in range(k + 1):
            length = row[j] + 1
            if j > 0:
                first, second = top[j - 1]
                other = second if first[1] == x else first
                length = max(length, other[0] + 1)
            extended[j] = length
        for j in range(k + 1):
            if extended[j] > row[j]:
                row[j] = extended[j]
                insert_top(top[j], extended[j], x)
        answer = max(answer, extended[k])
    return answer


def insert_top(entry: list, length: int, value: int) -> None:
    first, second = entry
    if first[1] == value:
        entry[0] = (length, value)
    elif second[1] == value:
        if length > first[0]:
            entry[0], entry[1] = (length, value), first
        else:
            entry[1] = (length, value)
    elif length > first[0]:
        entry[0], entry[1] = (length, value), first
    elif length > second[0]:
        entry[1] = (length, value)
