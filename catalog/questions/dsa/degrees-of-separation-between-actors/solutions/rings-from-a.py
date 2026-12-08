def within_six_degrees(movies: list[list[str]], a: str, b: str) -> bool:
    if a == b:
        return True
    movies_of: dict[str, list[int]] = {}
    for i, cast in enumerate(movies):
        for actor in cast:
            movies_of.setdefault(actor, []).append(i)
    used = [False] * len(movies)
    seen = {a}
    frontier = [a]
    for _ in range(6):
        nxt = []
        for actor in frontier:
            for i in movies_of.get(actor, ()):
                if used[i]:
                    continue
                used[i] = True
                for other in movies[i]:
                    if other == b:
                        return True
                    if other not in seen:
                        seen.add(other)
                        nxt.append(other)
        frontier = nxt
    return False
