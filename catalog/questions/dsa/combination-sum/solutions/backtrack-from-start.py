def combination_sum(candidates: list[int], target: int) -> list[list[int]]:
    ordered = sorted(candidates)
    result = []
    path = []

    def search(start: int, remaining: int) -> None:
        if remaining == 0:
            result.append(path[:])
            return
        for i in range(start, len(ordered)):
            c = ordered[i]
            if c > remaining:
                break
            path.append(c)
            # Pass i, not i + 1: the same candidate may be picked again, but earlier ones are never revisited.
            search(i, remaining - c)
            path.pop()

    search(0, target)
    return result
