def ambiguous_coordinates(s: str) -> list[str]:
    digits = s[1:-1]

    def readings(part: str) -> list[str]:
        found = []
        reading = part
        front_ok = part == "0" or part[0] != "0"
        allowed = front_ok  # with no point, only the front matters
        if allowed:
            found.append(reading)
        for point in range(1, len(part)):
            whole, frac = part[:point], part[point:]
            reading = whole + "." + frac
            front_ok = whole == "0" or whole[0] != "0"
            end_ok = frac[-1] != "0"
            allowed = front_ok and end_ok
            if allowed:
                found.append(reading)
        return found

    answers = []
    for cut in range(1, len(digits)):
        x_part, y_part = digits[:cut], digits[cut:]
        xs = readings(x_part)
        ys = readings(y_part)
        for x in xs:
            for y in ys:
                answers.append(f"({x}, {y})")
    return answers
