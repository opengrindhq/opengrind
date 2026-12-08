def partitions(n: int) -> list[list[int]]:
    result = []
    current = []

    def build(remaining: int, smallest: int) -> None:
        if remaining == 0:
            result.append(current[:])
            return
        for part in range(smallest, remaining + 1):
            current.append(part)
            build(remaining - part, part)
            current.pop()

    build(n, 1)
    return result
