def partitions(n: int) -> list[list[int]]:
    # Wrong on purpose: a part may repeat only if it is 1 or 2; repeats of 3 and up are wrongly banned.
    result = []
    current = []

    def build(remaining: int, smallest: int) -> None:
        if remaining == 0:
            result.append(current[:])
            return
        for part in range(smallest, remaining + 1):
            current.append(part)
            build(remaining - part, part if part <= 2 else part + 1)
            current.pop()

    build(n, 1)
    return result
