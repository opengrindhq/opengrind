def ambiguous_coordinates(s: str) -> list[str]:
    digits = s[1:-1]

    def readings(part: str) -> list[str]:
        found = []
        if part == "0" or part[0] != "0":
            found.append(part)
        for cut in range(1, len(part)):
            whole, frac = part[:cut], part[cut:]
            if (whole == "0" or whole[0] != "0") and frac[-1] != "0":
                found.append(whole + "." + frac)
        return found

    answers = []
    for cut in range(1, len(digits)):
        for x in readings(digits[:cut]):
            for y in readings(digits[cut:]):
                answers.append(f"({x}, {y})")
    return answers
