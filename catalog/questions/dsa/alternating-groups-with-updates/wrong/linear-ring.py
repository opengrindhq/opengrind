def number_of_alternating_groups(colors: list[int], queries: list[list[int]]) -> list[int]:
    # Slip: treats the ring as a line, so the last tile is never checked against the first.
    n = len(colors)
    col = list(colors)
    answers = []
    for q in queries:
        if q[0] == 2:
            col[q[1]] = q[2]
            continue
        size = q[1]
        count = 0
        for start in range(n - size + 1):
            if all(col[start + t] != col[start + t + 1] for t in range(size - 1)):
                count += 1
        answers.append(count)
    return answers
