def sort_string(s: str) -> str:
    # Wrong on purpose: the loop stops at y, so the letter z is never written.
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - ord('a')] += 1
    return ''.join(chr(ord('a') + i) * counts[i] for i in range(25))
