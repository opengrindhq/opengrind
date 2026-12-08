def is_substring_present(s: str) -> bool:
    pairs = {s[i:i + 2] for i in range(len(s) - 1)}
    reversed_s = s[::-1]
    reversed_pairs = {reversed_s[i:i + 2] for i in range(len(reversed_s) - 1)}
    return not pairs.isdisjoint(reversed_pairs)
