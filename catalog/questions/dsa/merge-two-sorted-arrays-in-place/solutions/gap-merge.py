def merge_in_place(first: list[int], second: list[int]) -> None:
    n, m = len(first), len(second)
    gap = (n + m + 1) // 2
    while gap > 0:
        for i in range(n + m - gap):
            j = i + gap
            # Positions n and up live in second, at position - n.
            a = first[i] if i < n else second[i - n]
            b = first[j] if j < n else second[j - n]
            if a > b:
                if i < n:
                    first[i] = b
                else:
                    second[i - n] = b
                if j < n:
                    first[j] = a
                else:
                    second[j - n] = a
        gap = 0 if gap == 1 else (gap + 1) // 2
