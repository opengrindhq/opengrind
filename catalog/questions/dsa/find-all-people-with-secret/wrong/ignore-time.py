def find_all_people(n: int, meetings: list[list[int]], first_person: int) -> list[int]:
    # Wrong on purpose: ignore the times and join everyone who ever meets, as if every meeting came first.
    parent = list(range(n))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for x, y, _ in meetings:
        parent[find(x)] = find(y)
    return [person for person in range(n) if find(person) in (find(0), find(first_person))]
