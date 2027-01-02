def longest_substring_with_at_most_k_normal(s: str, is_normal: list[bool], k: int) -> int:
    left = 0
    normals = 0
    best = 0
    for right in range(len(s)):
        if is_normal[right]:
            normals += 1
        while normals > k:
            if is_normal[left]:
                normals -= 1
            left += 1
        length = right - left + 1
        best = max(best, length)
    return best
