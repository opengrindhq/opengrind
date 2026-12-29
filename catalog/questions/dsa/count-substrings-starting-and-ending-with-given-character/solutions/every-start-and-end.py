def count_substrings(s: str, c: str) -> int:
    count = 0
    for start in range(len(s)):
        if s[start] != c:
            continue
        for end in range(start, len(s)):
            if s[end] == c:
                count += 1
    return count
