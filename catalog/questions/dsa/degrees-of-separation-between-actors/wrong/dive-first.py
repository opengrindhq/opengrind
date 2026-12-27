def within_six_degrees(movies: list[list[str]], a: str, b: str) -> bool:
    # Wrong on purpose: follows one route as far as it goes before trying the next, and never visits an actor twice.
    movies_of: dict[str, list[int]] = {}
    for i, cast in enumerate(movies):
        for actor in cast:
            movies_of.setdefault(actor, []).append(i)
    steps_to: dict[str, int] = {}  # everyone visited, with the steps taken to get there

    def visit(actor: str, steps: int) -> bool:
        steps_to[actor] = steps
        if actor == b:
            return True
        if steps == 6:
            return False
        for i in movies_of.get(actor, ()):
            for other in movies[i]:
                if other not in steps_to and visit(other, steps + 1):
                    return True
        return False

    return visit(a, 0)
