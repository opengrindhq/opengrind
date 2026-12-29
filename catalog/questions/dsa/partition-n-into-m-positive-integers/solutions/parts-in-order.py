def partition_into_parts(n: int, m: int) -> list[list[int]]:
    result = []

    def build(remaining: int, parts_left: int, smallest: int, current: list[int]) -> None:
        if parts_left == 0:
            if remaining == 0:
                way = current[:]
                result.append(way)
            return
        # The next part is the smallest of the parts left, so it is at most an even share of what remains.
        share = remaining // parts_left
        for p in range(smallest, share + 1):
            current.append(p)
            build(remaining - p, parts_left - 1, p, current)
            current.pop()

    build(n, m, 1, [])
    return result
