def push_dominoes(dominoes: str) -> str:
    # Wrong on purpose: when pushes meet, an odd middle domino falls right.
    cells = list("L" + dominoes + "R")
    last = 0
    for i in range(1, len(cells)):
        if cells[i] == ".":
            continue
        left, right = cells[last], cells[i]
        gap = i - last - 1
        if left == right:
            for k in range(last + 1, i):
                cells[k] = left
        elif left == "R" and right == "L":
            for k in range((gap + 1) // 2):
                cells[last + 1 + k] = "R"
            for k in range(gap // 2):
                cells[i - 1 - k] = "L"
        last = i
    return "".join(cells[1:-1])
