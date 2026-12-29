def divide_string(s: str, k: int, fill: str) -> list[str]:
    # Wrong on purpose: always adds k minus the leftover, so an exact fit gets an extra all-fill group.
    leftover = len(s) % k
    pad = k - leftover
    padded = s + fill * pad
    groups = []
    for i in range(0, len(padded), k):
        group = padded[i:i + k]
        groups.append(group)
    return groups
