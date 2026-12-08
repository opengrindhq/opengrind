def possible_bipartition(n: int, dislikes: list[list[int]]) -> bool:
    # Wrong on purpose: people are placed in label order, and a person's group is fixed when they are first placed.
    dislike = {p: [] for p in range(1, n + 1)}
    for a, b in dislikes:
        dislike[a].append(b)
        dislike[b].append(a)
    group = {}
    for person in range(1, n + 1):
        placed = [group[q] for q in dislike[person] if q in group]
        if 0 not in placed:
            group[person] = 0
        elif 1 not in placed:
            group[person] = 1
        else:
            return False
    return True
