def possible_bipartition(n: int, dislikes: list[list[int]]) -> bool:
    # Wrong on purpose: people are placed in label order, and a person's group is fixed when they are first placed.
    dislike = {p: [] for p in range(1, n + 1)}
    for a, b in dislikes:
        dislike[a].append(b)
        dislike[b].append(a)
    group = [-1] * (n + 1)
    for person in range(1, n + 1):
        # The disliked people who already have a group, and the groups they are in.
        against = [q for q in dislike[person] if group[q] != -1]
        taken = [group[q] for q in against]
        if 0 not in taken:
            group[person] = 0
        elif 1 not in taken:
            group[person] = 1
        else:
            return False
    return True
