def sum_excluding_self(arr: list[int]) -> list[int]:
    # Wrong on purpose: adds up only the elements before each position, forgetting those after it.
    out = []
    running = 0
    for x in arr:
        out.append(running)
        running += x
    return out
