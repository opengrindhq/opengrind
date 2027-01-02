def sort_string(s: str) -> str:
    counts = [0] * 26  # one count for each letter, a to z
    for ch in s:
        slot = ord(ch) - ord('a')  # a is slot 0, z is slot 25
        counts[slot] += 1
    out = []
    for i in range(26):
        letter = chr(ord('a') + i)
        for _ in range(counts[i]):
            out.append(letter)
    return ''.join(out)
