def possible_bipartition(n: int, dislikes: list[list[int]]) -> bool:
    # Wrong on purpose: only three people who all dislike each other are looked for, so longer odd rings pass.
    dislike = set()
    for a, b in dislikes:
        dislike.add((a, b))
        dislike.add((b, a))
    for a, b in dislikes:
        for c in range(1, n + 1):
            if (a, c) in dislike and (b, c) in dislike:
                return False
    return True
