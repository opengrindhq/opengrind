from collections import Counter


def reorganize_string(s: str) -> str:
    n = len(s)
    counts = Counter(s)
    if max(counts.values()) > (n + 1) // 2:
        return ""
    # Most common letters first, each letter's copies together. The even places are filled before the odd ones,
    # so the letter with the most copies takes the even places and its copies never touch.
    letters = []
    for letter, count in counts.most_common():
        letters.extend([letter] * count)
    slots = list(range(0, n, 2)) + list(range(1, n, 2))
    out = [""] * n
    for slot, letter in zip(slots, letters):
        out[slot] = letter
    return "".join(out)
