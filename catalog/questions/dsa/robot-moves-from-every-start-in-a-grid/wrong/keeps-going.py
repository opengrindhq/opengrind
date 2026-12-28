def execute_instructions(n: int, start_pos: list[int], s: str) -> list[int]:
    # Wrong on purpose: counts every move that lands inside the grid, even after an earlier move has left it.
    steps_by_letter = {"L": (0, -1), "R": (0, 1), "U": (-1, 0), "D": (1, 0)}
    answer = []
    for i in range(len(s)):
        row, col = start_pos
        count = 0
        for j in range(i, len(s)):
            move = s[j]
            row_step, col_step = steps_by_letter[move]
            row += row_step
            col += col_step
            inside = 0 <= row < n and 0 <= col < n
            if inside:
                count += 1
        answer.append(count)
    return answer
