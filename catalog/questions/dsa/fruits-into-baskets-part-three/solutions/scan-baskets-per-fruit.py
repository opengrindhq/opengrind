def num_of_unplaced_fruits(fruits: list[int], baskets: list[int]) -> int:
    free = list(baskets)
    unplaced = 0
    for fruit in fruits:
        for j, capacity in enumerate(free):
            if capacity >= fruit:
                free[j] = 0
                break
        else:
            unplaced += 1
    return unplaced
