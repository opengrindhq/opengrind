def partition_labels(s: str) -> list[int]:
    # Wrong on purpose: cuts after any letter that never appears again, whatever else is still open.
    sizes = []
    start = 0
    for i, ch in enumerate(s):
        if s.rfind(ch) == i:
            sizes.append(i - start + 1)
            start = i + 1
    return sizes
