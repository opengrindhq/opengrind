def maximum_binary_string(binary: str) -> str:
    cells = list(binary)
    # Where the zero we are keeping stands now. -1 until we meet one.
    lone = -1
    for i in range(len(cells)):
        if cells[i] == "1":
            continue
        if lone == -1:
            lone = i
            continue
        # Step this zero left, one 10 -> 01 at a time, until it touches the kept zero.
        for left in range(i - 1, lone, -1):
            replace(cells, left, "01")
        # Now they are a 00 pair. Make it 10, and the kept zero is one place further right.
        replace(cells, lone, "10")
        lone += 1
    return "".join(cells)


def replace(chars, left, pair):
    chars[left], chars[left + 1] = pair
