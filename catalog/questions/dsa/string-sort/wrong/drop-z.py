def sort_string(s: str) -> str:
    # Wrong on purpose: the second walk stops at y, so the letter z is never written.
    counts = [0] * 26
    for ch in s:
        slot = ord(ch) - ord('a')
        counts[slot] += 1
    out = []
    for i in range(25):
        letter = chr(ord('a') + i)
        for _ in range(counts[i]):
            out.append(letter)
    return ''.join(out)
