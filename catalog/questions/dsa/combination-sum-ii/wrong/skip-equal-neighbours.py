def combination_sum2(candidates: list[int], target: int) -> list[list[int]]:
    # Wrong on purpose: a value equal to the one before it is skipped at every point, not only at the same one.
    candidates = sorted(candidates)
    result = []
    chosen = []

    def walk(start: int, remaining: int) -> None:
        if remaining == 0:
            result.append(chosen[:])
            return
        for i in range(start, len(candidates)):
            if i > 0 and candidates[i] == candidates[i - 1]:
                continue
            if candidates[i] > remaining:
                break
            chosen.append(candidates[i])
            walk(i + 1, remaining - candidates[i])
            chosen.pop()

    walk(0, target)
    return result
