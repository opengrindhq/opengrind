def combination_sum(candidates: list[int], target: int) -> list[list[int]]:
    # Wrong on purpose: treats each candidate as usable only once, the rule from a different problem.
    ordered = sorted(candidates)
    result = []
    path = []

    def search(start: int, remaining: int) -> None:
        if remaining == 0:
            result.append(path[:])
            return
        for i in range(start, len(ordered)):
            if ordered[i] > remaining:
                break
            path.append(ordered[i])
            search(i + 1, remaining - ordered[i])
            path.pop()

    search(0, target)
    return result
