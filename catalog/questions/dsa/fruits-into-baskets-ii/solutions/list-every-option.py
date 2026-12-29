def num_of_unplaced_fruits(fruits: list[int], baskets: list[int]) -> int:
    taken = [False] * len(baskets)
    unplaced = 0
    for i, fruit in enumerate(fruits):
        options = []
        for j, capacity in enumerate(baskets):
            if not taken[j] and capacity >= fruit:
                options.append(j)
        if options:
            chosen = options[0]
            taken[chosen] = True
        else:
            unplaced += 1
    return unplaced
