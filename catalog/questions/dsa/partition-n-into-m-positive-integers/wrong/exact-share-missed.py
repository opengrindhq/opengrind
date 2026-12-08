def partition_into_parts(n: int, m: int) -> list[list[int]]:
    result = []

    def build(remaining: int, parts_left: int, smallest: int, current: list[int]) -> None:
        if parts_left == 0:
            if remaining == 0:
                result.append(current[:])
            return
        # Wrong on purpose: the cap stops one short when the parts left divide what remains exactly.
        top = remaining if parts_left == 1 else (remaining - 1) // parts_left
        for p in range(smallest, top + 1):
            current.append(p)
            build(remaining - p, parts_left - 1, p, current)
            current.pop()

    build(n, m, 1, [])
    return result
