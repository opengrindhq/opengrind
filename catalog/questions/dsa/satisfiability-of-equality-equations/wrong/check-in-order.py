def equations_possible(equations: list[str]) -> bool:
    # Wrong on purpose: checks each != as it is read, before later == equations have joined the letters.
    parent = list(range(26))

    def find(letter: int) -> int:
        while parent[letter] != letter:
            letter = parent[letter]
        return letter

    for eq in equations:
        x, y = ord(eq[0]) - 97, ord(eq[3]) - 97
        root_x, root_y = find(x), find(y)
        if eq[1] == "=":
            parent[root_x] = root_y
        elif root_x == root_y:
            return False
    return True
