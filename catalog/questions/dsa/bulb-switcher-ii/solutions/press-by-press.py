# Button b flips the bulbs whose label leaves the given rest when divided by the gap: RULES[b - 1] is (gap, rest).
RULES = [(1, 0), (2, 0), (2, 1), (3, 1)]
OTHER = {"1": "0", "0": "1"}  # 1 is on, 0 is off


def flip_lights(n, presses):
    wiring = []  # one row for each button: what it does to each bulb
    for button in range(1, 5):
        gap, rest = RULES[button - 1]
        wiring.append(["flip" if bulb % gap == rest else "keep" for bulb in range(1, n + 1)])

    reached = ["1" * n]
    for count in range(1, presses + 1):
        before = reached
        reached = []
        for pattern in before:
            results = [
                "".join(OTHER[light] if action == "flip" else light for light, action in zip(pattern, row))
                for row in wiring
            ]
            # Keep each pattern once, however many ways lead to it.
            fresh = [result for result in dict.fromkeys(results) if result not in reached]
            reached = reached + fresh
    return len(reached)
