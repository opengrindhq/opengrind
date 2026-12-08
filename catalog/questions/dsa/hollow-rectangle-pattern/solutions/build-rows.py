def hollow_rectangle(height: int, breadth: int) -> list[str]:
    rows = []
    for r in range(height):
        if r == 0 or r == height - 1 or breadth == 1:
            rows.append("*" * breadth)
        else:
            rows.append("*" + " " * (breadth - 2) + "*")
    return rows
