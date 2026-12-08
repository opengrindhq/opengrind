def execute_instructions(n: int, start_pos: list[int], s: str) -> list[int]:
    steps_by_letter = {"L": (0, -1), "R": (0, 1), "U": (-1, 0), "D": (1, 0)}
    answer = []
    for i in range(len(s)):
        row, col = start_pos
        count = 0
        for move in s[i:]:
            dr, dc = steps_by_letter[move]
            row += dr
            col += dc
            if not (0 <= row < n and 0 <= col < n):
                break
            count += 1
        answer.append(count)
    return answer
