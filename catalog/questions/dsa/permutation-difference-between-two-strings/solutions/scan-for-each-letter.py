def find_permutation_difference(s: str, t: str) -> int:
    total = 0
    for i, ch in enumerate(s):
        for j in range(len(t)):
            if t[j] == ch:
                gap = abs(i - j)
                total += gap
                break
    return total
