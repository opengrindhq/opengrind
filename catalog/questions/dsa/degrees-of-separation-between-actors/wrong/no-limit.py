def within_six_degrees(movies: list[list[str]], a: str, b: str) -> bool:
    # Wrong on purpose: searches until b is found, with no six-step limit.
    if a == b:
        return True
    links: dict[str, set[str]] = {}
    for cast in movies:
        for actor in cast:
            links.setdefault(actor, set()).update(cast)
    seen = {a}
    frontier = [a]
    while frontier:
        nxt = []
        for actor in frontier:
            for other in links.get(actor, ()):
                if other == b:
                    return True
                if other not in seen:
                    seen.add(other)
                    nxt.append(other)
        frontier = nxt
    return False
