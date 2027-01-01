def find_permutation_difference(s: str, t: str) -> int:
    position = {}
    for k, letter in enumerate(t):
        position[letter] = k
    total = 0
    for i, ch in enumerate(s):
        j = position[ch]
        gap = abs(i - j)
        total += gap
    return total
