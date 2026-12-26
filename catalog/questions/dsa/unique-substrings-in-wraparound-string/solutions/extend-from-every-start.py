def find_substring_in_wraparound_string(s: str) -> int:
    n = len(s)
    # seen[c][k]: a valid piece of length k ending with letter c has been found.
    seen = [[False] * (n + 1) for _ in range(26)]
    total = 0
    for start in range(n):
        for end in range(start, n):
            ch = s[end]
            follows = True
            if end > start:
                before = s[end - 1]
                follows = (ord(ch) - ord(before)) % 26 == 1
            if not follows:
                break
            letter = ord(ch) - ord("a")
            length = end - start + 1
            found = seen[letter][length]
            if not found:
                seen[letter][length] = True
                total += 1
    return total
