def min_additions(s: str) -> int:
    lengths = []
    i = 0
    while i < len(s):
        j = i
        while j < len(s) and s[j] == s[i]:
            j += 1
        lengths.append(j - i)
        i = j
    longest = max(lengths)
    total = 0
    for length in lengths:
        gap = longest - length
        total += gap
    return total
