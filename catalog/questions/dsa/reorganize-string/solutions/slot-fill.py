from collections import Counter


def reorganize_string(s: str) -> str:
    n = len(s)
    counts = Counter(s)
    most = max(counts.values())
    limit = (n + 1) // 2  # one copy for each pair of places, and one for a place left over
    if most > limit:
        return ""
    out = [""] * n
    slot = 0
    # Most common letter first. Places 0, 2, 4, ... are filled before places 1, 3, 5, ...
    for letter, count in counts.most_common():
        for copy in range(count):
            out[slot] = letter
            slot += 2
            if slot >= n:
                slot = 1
    return "".join(out)
