def partitions(n: int) -> list[list[int]]:
    # Wrong on purpose: parts are capped at 12, as if no part could be larger than that.
    result = []
    current = []

    def build(remaining: int, smallest: int) -> None:
        if remaining == 0:
            result.append(current[:])
            return
        for part in range(smallest, min(remaining, 12) + 1):
            current.append(part)
            build(remaining - part, part)
            current.pop()

    build(n, 1)
    return result
