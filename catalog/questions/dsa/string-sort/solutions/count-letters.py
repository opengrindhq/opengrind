def sort_string(s: str) -> str:
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - ord('a')] += 1
    return ''.join(chr(ord('a') + i) * counts[i] for i in range(26))
