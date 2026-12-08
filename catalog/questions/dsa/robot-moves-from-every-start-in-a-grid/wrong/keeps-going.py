def execute_instructions(n: int, start_pos: list[int], s: str) -> list[int]:
    # Wrong on purpose: counts every move that lands inside the grid, even after an earlier move has left it.
    steps_by_letter = {"L": (0, -1), "R": (0, 1), "U": (-1, 0), "D": (1, 0)}
    answer = []
    for i in range(len(s)):
        row, col = start_pos
        count = 0
        for move in s[i:]:
            dr, dc = steps_by_letter[move]
            row += dr
            col += dc
            if 0 <= row < n and 0 <= col < n:
                count += 1
        answer.append(count)
    return answer
