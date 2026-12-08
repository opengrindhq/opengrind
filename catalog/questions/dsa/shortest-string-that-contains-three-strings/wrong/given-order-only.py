def minimum_string(a: str, b: str, c: str) -> str:
    # Wrong on purpose: the strings are only joined in the order they were given.
    def join(left: str, right: str) -> str:
        if right in left:
            return left
        for k in range(min(len(left), len(right)), 0, -1):
            if left.endswith(right[:k]):
                return left + right[k:]
        return left + right

    return join(join(a, b), c)
