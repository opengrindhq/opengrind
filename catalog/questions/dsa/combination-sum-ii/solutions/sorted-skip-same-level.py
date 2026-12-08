def combination_sum2(candidates: list[int], target: int) -> list[list[int]]:
    candidates = sorted(candidates)
    result = []
    chosen = []

    def walk(start: int, remaining: int) -> None:
        if remaining == 0:
            result.append(chosen[:])
            return
        for i in range(start, len(candidates)):
            # Equal values are interchangeable here, so only the first of them is tried at this point.
            if i > start and candidates[i] == candidates[i - 1]:
                continue
            if candidates[i] > remaining:
                break
            chosen.append(candidates[i])
            walk(i + 1, remaining - candidates[i])
            chosen.pop()

    walk(0, target)
    return result
