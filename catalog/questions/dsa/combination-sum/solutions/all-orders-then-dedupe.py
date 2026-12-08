def combination_sum(candidates: list[int], target: int) -> list[list[int]]:
    found = set()

    def walk(remaining: int, path: list[int]) -> None:
        if remaining == 0:
            found.add(tuple(sorted(path)))
            return
        for c in candidates:
            if c <= remaining:
                path.append(c)
                walk(remaining - c, path)
                path.pop()

    walk(target, [])
    return [list(combo) for combo in found]
