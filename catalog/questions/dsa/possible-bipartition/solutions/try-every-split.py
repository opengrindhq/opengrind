def possible_bipartition(n: int, dislikes: list[list[int]]) -> bool:
    splits = 1 << n
    # Bit i of the mask says which group person i + 1 is in. Try every split.
    for mask in range(splits):
        # People are numbered from 1, so place 0 is not used.
        group = [0] + [(mask >> i) & 1 for i in range(n)]
        # The first dislike with both people in one group, if there is one.
        clash = next((pair for pair in dislikes if group[pair[0]] == group[pair[1]]), None)
        if clash is None:
            return True
    return False
