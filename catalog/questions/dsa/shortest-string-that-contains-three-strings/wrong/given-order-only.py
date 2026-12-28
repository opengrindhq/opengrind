def minimum_string(a: str, b: str, c: str) -> str:
    # Wrong on purpose: the strings are only joined in the order they were given.
    def join(left: str, right: str) -> str:
        if right in left:
            return left
        for k in range(min(len(left), len(right)), -1, -1):
            # Slide right along, so that its first k letters stand under the last k of left.
            # At k = 0 it stands after left, which always fits.
            offset = len(left) - k
            placed = " " * offset + right
            joined = left + right[k:]
            same = left[offset:] == right[:k]
            if same:
                return joined

    return join(join(a, b), c)
