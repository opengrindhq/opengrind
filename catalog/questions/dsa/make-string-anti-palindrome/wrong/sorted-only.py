def make_anti_palindrome(s: str) -> str:
    # Wrong on purpose: if the letters can be placed at all, return them sorted without checking the mirrored pairs.
    if max(s.count(ch) for ch in set(s)) > len(s) // 2:
        return "-1"
    return "".join(sorted(s))
