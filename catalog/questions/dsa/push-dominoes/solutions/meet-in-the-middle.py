def push_dominoes(dominoes: str) -> str:
    # Sentinels: a left push before the line and a right push after it.
    cells = list("L" + dominoes + "R")
    last = 0  # position of the last pushed domino, or of a sentinel
    for i in range(1, len(cells)):
        if cells[i] == ".":
            continue
        left, right = cells[last], cells[i]
        gap = i - last - 1
        if left == right:
            for k in range(last + 1, i):
                cells[k] = left
        elif left == "R" and right == "L":
            # The two waves meet in the middle; an odd middle domino stays standing.
            for k in range(gap // 2):
                cells[last + 1 + k] = "R"
                cells[i - 1 - k] = "L"
        last = i
    return "".join(cells[1:-1])
