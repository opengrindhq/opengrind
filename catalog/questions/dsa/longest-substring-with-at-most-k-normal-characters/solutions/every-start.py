def longest_substring_with_at_most_k_normal(s: str, is_normal: list[bool], k: int) -> int:
    best = 0
    for start in range(len(s)):
        normals = 0
        for end in range(start, len(s)):
            if is_normal[end]:
                normals += 1
                if normals > k:
                    break
            length = end - start + 1
            best = max(best, length)
    return best
