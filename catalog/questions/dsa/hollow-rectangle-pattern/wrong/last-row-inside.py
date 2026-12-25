def hollow_rectangle(height: int, breadth: int) -> list[str]:
    # Wrong on purpose: the bottom row is built like a middle row, with spaces between its ends.
    rows = []
    for r in range(height):
        if r == 0 or breadth == 1:
            rows.append("*" * breadth)
        else:
            rows.append("*" + " " * (breadth - 2) + "*")
    return rows
