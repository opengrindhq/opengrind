def calculate_score(instructions: list[str], values: list[int]) -> int:
    # Wrong on purpose: only the upper bound is checked, so a negative index wraps around in Python.
    n = len(instructions)
    visited = [False] * n
    score = 0
    i = 0
    while i < n and not visited[i]:
        visited[i] = True
        if instructions[i] == "add":
            score += values[i]
            i += 1
        else:
            i += values[i]
    return score
