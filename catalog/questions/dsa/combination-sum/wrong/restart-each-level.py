def combination_sum(candidates: list[int], target: int) -> list[list[int]]:
    # Wrong on purpose: every level tries all the candidates again, so one set appears once per order.
    result = []
    path = []

    def search(remaining: int) -> None:
        if remaining == 0:
            result.append(path[:])
            return
        for c in candidates:
            if c <= remaining:
                path.append(c)
                search(remaining - c)
                path.pop()

    search(target)
    return result
