def partition_labels(s: str) -> list[int]:
    sizes = []
    start = 0
    while start < len(s):
        end = start
        i = start
        while i <= end:
            # Every copy of this letter has to fall inside the piece.
            ch = s[i]
            last = s.rfind(ch)
            end = max(end, last)
            i += 1
        sizes.append(end - start + 1)
        start = end + 1
    return sizes
