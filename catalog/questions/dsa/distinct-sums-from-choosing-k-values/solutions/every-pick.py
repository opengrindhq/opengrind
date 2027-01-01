def distinct_sums(a: int, b: int, k: int) -> list[int]:
    totals = []

    def pick(left: int, so_far: int) -> None:
        if left == 0:
            total = so_far
            totals.append(total)
            return
        for worth in (a, b):
            pick(left - 1, so_far + worth)

    pick(k, 0)
    return sorted(set(totals))
