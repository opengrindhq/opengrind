def longest_subsequence(nums: list[int], k: int) -> int:
    # best[value][j]: the longest subsequence so far that ends with this value and uses at most j switches.
    best: dict[int, list[int]] = {}
    # For each switch count j: the two best entries (length, value) under two different values.
    top = [[(0, None), (0, None)] for _ in range(k + 1)]
    answer = 0
    for x in nums:
        row = best.get(x, [0] * (k + 1))
        # Repeat x: one longer, no switch paid.
        stay = [length + 1 for length in row]
        # Switch to x: for each switch count, the longest entry under a different value.
        others = [second if first[1] == x else first for first, second in top]
        # The switch is read one switch count lower, because it pays one.
        extended = [stay[0]] + [max(stay[j], others[j - 1][0] + 1) for j in range(1, k + 1)]
        best[x] = extended
        for j in range(k + 1):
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
