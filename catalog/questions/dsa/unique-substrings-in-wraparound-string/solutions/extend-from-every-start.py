def find_substring_in_wraparound_string(s: str) -> int:
    n = len(s)
    # seen[c][k]: a valid piece of length k ending with letter c has been found.
    seen = [bytearray(n + 1) for _ in range(26)]
    total = 0
    for start in range(n):
        for end in range(start, n):
            if end > start and (ord(s[end]) - ord(s[end - 1])) % 26 != 1:
                break
            letter = ord(s[end]) - ord("a")
            length = end - start + 1
            if not seen[letter][length]:
                seen[letter][length] = 1
                total += 1
    return total
