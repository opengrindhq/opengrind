def partition_labels(s: str) -> list[int]:
    # Wrong on purpose: the piece only reaches the last copy of its first letter.
    sizes = []
    start = 0
    while start < len(s):
        end = s.rfind(s[start])
        sizes.append(end - start + 1)
        start = end + 1
    return sizes
