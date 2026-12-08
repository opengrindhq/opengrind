def is_substring_present(s: str) -> bool:
    # Wrong on purpose: a pair matches when its two letters appear in either order.
    pairs = {frozenset(s[i:i + 2]) for i in range(len(s) - 1)}
    reversed_s = s[::-1]
    return any(frozenset(reversed_s[i:i + 2]) in pairs for i in range(len(reversed_s) - 1))
