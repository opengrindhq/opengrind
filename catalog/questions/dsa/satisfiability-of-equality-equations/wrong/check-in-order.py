def equations_possible(equations: list[str]) -> bool:
    # Wrong on purpose: checks each != as it is read, before later == equations have joined the letters.
    parent = list(range(26))

    def find(x: int) -> int:
        while parent[x] != x:
            x = parent[x]
        return x

    for eq in equations:
        a, b = ord(eq[0]) - 97, ord(eq[3]) - 97
        if eq[1] == "=":
            parent[find(a)] = find(b)
        elif find(a) == find(b):
            return False
    return True
