def partition_into_parts(n: int, m: int) -> list[list[int]]:
    found = set()
    order = []

    def build(remaining: int, parts_left: int) -> None:
        if parts_left == 1:
            # The last part takes all that is left. Every order of the same parts sorts the same way.
            combo = tuple(sorted(order + [remaining]))
            found.add(combo)
            return
        # Leave at least 1 for each later part.
        for part in range(1, remaining - parts_left + 2):
            order.append(part)
            build(remaining - part, parts_left - 1)
            order.pop()

    build(n, m)
    return [list(combo) for combo in found]
