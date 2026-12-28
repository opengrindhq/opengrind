def flip_lights(n, presses):
    # Wrong on purpose: counts one pattern for each button, though in a small room two buttons can do the same thing.
    if presses == 0:
        return 1
    rules = [(1, 0), (2, 0), (2, 1), (3, 1)]
    results = []
    for button in range(1, 5):
        gap, rest = rules[button - 1]
        result = "".join("0" if bulb % gap == rest else "1" for bulb in range(1, n + 1))
        results.append(result)
    if presses == 1:
        return len(results)
    return 7 if presses == 2 else 8
