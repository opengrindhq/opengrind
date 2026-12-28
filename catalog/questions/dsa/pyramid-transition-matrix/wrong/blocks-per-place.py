def pyramid_transition(bottom: str, allowed: list[str]) -> bool:
    # Wrong on purpose: each place keeps every block it could hold, and forgets which choices go together.
    tops = {}
    for pattern in allowed:
        tops.setdefault(pattern[:2], []).append(pattern[2])
    places = [{block} for block in bottom]
    while len(places) > 1:
        above = []
        for i in range(len(places) - 1):
            fits = set()
            for left in places[i]:
                for right in places[i + 1]:
                    fits.update(tops.get(left + right, []))
            above.append(fits)
        places = above
    return len(places[0]) > 0
