def partition_into_parts(n: int, m: int) -> list[list[int]]:
    result = []

    def build(remaining: int, parts_left: int, smallest: int, current: list[int]) -> None:
        if parts_left == 0:
            if remaining == 0:
                result.append(current[:])
            return
        # The smallest of the parts left is at most an even share of what remains.
        for p in range(smallest, remaining // parts_left + 1):
            current.append(p)
            build(remaining - p, parts_left - 1, p, current)
            current.pop()

    build(n, m, 1, [])
    return result
