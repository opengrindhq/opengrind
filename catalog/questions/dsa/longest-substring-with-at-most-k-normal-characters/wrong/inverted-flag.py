def longest_substring_with_at_most_k_normal(s: str, is_normal: list[bool], k: int) -> int:
    # Wrong on purpose: counts the special characters instead of the normal ones.
    left = 0
    specials = 0
    best = 0
    for right in range(len(s)):
        if not is_normal[right]:
            specials += 1
        while specials > k:
            if not is_normal[left]:
                specials -= 1
            left += 1
        best = max(best, right - left + 1)
    return best
