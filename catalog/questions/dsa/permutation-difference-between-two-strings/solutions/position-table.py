def find_permutation_difference(s: str, t: str) -> int:
    position_in_t = {ch: i for i, ch in enumerate(t)}
    total = 0
    for i, ch in enumerate(s):
        total += abs(i - position_in_t[ch])
    return total
