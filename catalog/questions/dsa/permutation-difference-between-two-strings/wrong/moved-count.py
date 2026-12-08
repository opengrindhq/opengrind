def find_permutation_difference(s: str, t: str) -> int:
    # Wrong on purpose: counts how many letters moved, not how far they moved.
    position_in_t = {ch: i for i, ch in enumerate(t)}
    return sum(1 for i, ch in enumerate(s) if position_in_t[ch] != i)
