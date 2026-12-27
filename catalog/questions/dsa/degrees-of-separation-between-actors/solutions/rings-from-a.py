def within_six_degrees(movies: list[list[str]], a: str, b: str) -> bool:
    if a == b:
        return True
    movies_of: dict[str, list[int]] = {}  # each actor's movies, by position
    for i, cast in enumerate(movies):
        for actor in cast:
            movies_of.setdefault(actor, []).append(i)
    opened = [False] * len(movies)
    steps_to = {a: 0}  # everyone reached so far, with their fewest steps from a
    frontier = [a]  # the actors reached in the round before
    for steps in range(1, 7):
        reached = []
        for actor in frontier:
            for i in movies_of.get(actor, ()):
                if opened[i]:
                    continue
                opened[i] = True
                for other in movies[i]:
                    if other == b:
                        return True
                    if other not in steps_to:
                        steps_to[other] = steps
                        reached.append(other)
        frontier = reached
    return False
