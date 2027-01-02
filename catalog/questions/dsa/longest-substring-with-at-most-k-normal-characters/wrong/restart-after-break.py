def longest_substring_with_at_most_k_normal(s: str, is_normal: list[bool], k: int) -> int:
    # Wrong on purpose: when one normal character is too many, start again just after it.
    best = 0
    start = 0
    normals = 0
    for i in range(len(s)):
        if is_normal[i]:
            normals += 1
        if normals > k:
            best = max(best, i - start)
            start = i + 1
            normals = 0
    return max(best, len(s) - start)
