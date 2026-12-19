def combination_sum(candidates: list[int], target: int) -> list[list[int]]:
    found = set()

    def walk(remaining: int, path: list[int]) -> None:
        if remaining == 0:
            # Every order of one combination sorts the same way, so the set keeps it once.
            combo = tuple(sorted(path))
            found.add(combo)
            return
        for c in candidates:
            if c <= remaining:
                path.append(c)
                walk(remaining - c, path)
                path.pop()

    walk(target, [])
    return [list(each) for each in found]
