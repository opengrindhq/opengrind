def divide_string(s: str, k: int, fill: str) -> list[str]:
    leftover = len(s) % k
    # The outer % k turns a whole extra group of k into 0.
    pad = (k - leftover) % k
    padded = s + fill * pad
    groups = []
    for i in range(0, len(padded), k):
        group = padded[i:i + k]
        groups.append(group)
    return groups
