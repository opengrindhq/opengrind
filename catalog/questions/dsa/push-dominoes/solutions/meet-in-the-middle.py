def push_dominoes(dominoes: str) -> str:
    # An added push at each end, facing out, so every stretch has two ends and nothing extra falls.
    cells = list("L" + dominoes + "R")
    last = 0  # position of the last push seen, the added one included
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
            half = gap // 2
            for k in range(half):
                cells[last + 1 + k] = "R"
                cells[i - 1 - k] = "L"
        last = i
    return "".join(cells[1:-1])
