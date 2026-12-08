def number_of_alternating_groups(colors: list[int], queries: list[list[int]]) -> list[int]:
    n = len(colors)
    col = list(colors)
    answers = []
    for q in queries:
        if q[0] == 2:
            col[q[1]] = q[2]
            continue
        size = q[1]
        # differs[p] is 1 when tile p and the tile after it have different colours.
        differs = [int(col[p] != col[(p + 1) % n]) for p in range(n)]
        # A group of `size` tiles starting at `start` alternates when its size - 1 pairs all differ.
        window = sum(differs[t] for t in range(size - 1))
        count = 0
        for start in range(n):
            if window == size - 1:
                count += 1
            window += differs[(start + size - 1) % n] - differs[start]
        answers.append(count)
    return answers
