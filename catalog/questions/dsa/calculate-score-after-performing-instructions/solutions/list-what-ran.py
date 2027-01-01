def calculate_score(instructions: list[str], values: list[int]) -> int:
    n = len(instructions)
    ran = []
    score = 0
    i = 0
    while 0 <= i < n:
        looks = 0
        repeat = False
        for old in ran:
            looks += 1
            if old == i:
                repeat = True
                break
        if repeat:
            break
        ran.append(i)
        action = instructions[i]
        value = values[i]
        if action == "add":
            score += value
            i += 1
        else:
            i += value
    return score
