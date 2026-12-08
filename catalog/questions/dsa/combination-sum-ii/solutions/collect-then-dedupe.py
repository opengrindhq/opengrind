def combination_sum2(candidates: list[int], target: int) -> list[list[int]]:
    candidates = sorted(candidates)
    found = set()
    chosen = []

    def walk(start: int, remaining: int) -> None:
        if remaining == 0:
            found.add(tuple(chosen))
            return
        for i in range(start, len(candidates)):
            if candidates[i] > remaining:
                break
            chosen.append(candidates[i])
            walk(i + 1, remaining - candidates[i])
            chosen.pop()

    walk(0, target)
    return [list(combo) for combo in found]
