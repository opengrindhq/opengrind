def find_permutation_difference(s: str, t: str) -> int:
    total = 0
    for i, ch in enumerate(s):
        total += abs(i - t.index(ch))
    return total
