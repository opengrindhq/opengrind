def combination_sum2(candidates: list[int], target: int) -> list[list[int]]:
    # Wrong on purpose: the unlimited version's rule, where the same candidate may be picked again.
    candidates = sorted(candidates)
    result = []
    chosen = []

    def walk(start: int, remaining: int) -> None:
        if remaining == 0:
            result.append(chosen[:])
            return
        for i in range(start, len(candidates)):
            if i > start and candidates[i] == candidates[i - 1]:
                continue
            if candidates[i] > remaining:
                break
            chosen.append(candidates[i])
            walk(i, remaining - candidates[i])
            chosen.pop()

    walk(0, target)
    return result
