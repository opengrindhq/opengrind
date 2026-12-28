def partitions(n: int) -> list[list[int]]:
    found = set()
    order = []

    def walk(remaining: int) -> None:
        if remaining == 0:
            # Every order of the same parts sorts the same way, so the set keeps it once.
            combo = tuple(sorted(order))
            found.add(combo)
            return
        for part in range(1, remaining + 1):
            order.append(part)
            walk(remaining - part)
            order.pop()

    walk(n)
    return [list(combo) for combo in found]
