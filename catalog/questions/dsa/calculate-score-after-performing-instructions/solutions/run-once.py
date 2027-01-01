def calculate_score(instructions: list[str], values: list[int]) -> int:
    n = len(instructions)
    visited = [False] * n
    score = 0
    i = 0
    while 0 <= i < n and not visited[i]:
        visited[i] = True
        action = instructions[i]
        value = values[i]
        if action == "add":
            score += value
            i += 1
        else:
            i += value
    return score
