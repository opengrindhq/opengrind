def equations_possible(equations: list[str]) -> bool:
    parent = list(range(26))

    def find(letter: int) -> int:
        while parent[letter] != letter:
            parent[letter] = parent[parent[letter]]  # halve the path as we go
            letter = parent[letter]
        return letter

    for eq in equations:
        if eq[1] == "=":
            x, y = ord(eq[0]) - 97, ord(eq[3]) - 97
            root_x, root_y = find(x), find(y)
            parent[root_x] = root_y
    for eq in equations:
        if eq[1] == "!":
            x, y = ord(eq[0]) - 97, ord(eq[3]) - 97
            root_x, root_y = find(x), find(y)
            if root_x == root_y:
                return False
    return True
