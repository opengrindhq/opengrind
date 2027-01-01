def calculate_score(instructions: list[str], values: list[int]) -> int:
    # Wrong on purpose: it takes every jump back for a repeat, but a jump can land back on an index that was skipped.
    n = len(instructions)
    score = 0
    i = 0
    while i < n:
        if instructions[i] == "add":
            score += values[i]
            i += 1
        elif values[i] <= 0:
            break
        else:
            i += values[i]
    return score
