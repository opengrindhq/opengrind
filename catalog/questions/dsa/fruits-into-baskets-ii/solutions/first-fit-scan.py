def num_of_unplaced_fruits(fruits: list[int], baskets: list[int]) -> int:
    taken = [False] * len(baskets)
    unplaced = 0
    for i, fruit in enumerate(fruits):
        placed = False
        for j, capacity in enumerate(baskets):
            free = not taken[j]
            fits = capacity >= fruit
            if free and fits:
                taken[j] = True
                placed = True
                break
        if not placed:
            unplaced += 1
    return unplaced
