def partition_labels(s: str) -> list[int]:
    sizes = []
    start = 0
    while start < len(s):
        end = start
        i = start
        while i <= end:
            # Every copy of this letter has to fall inside the piece.
            end = max(end, s.rfind(s[i]))
            i += 1
        sizes.append(end - start + 1)
        start = end + 1
    return sizes
