def num_of_unplaced_fruits(fruits: list[int], baskets: list[int]) -> int:
    taken = [False] * len(baskets)
    unplaced = 0
    for fruit in fruits:
        for j, capacity in enumerate(baskets):
            if not taken[j] and capacity >= fruit:
                taken[j] = True
                break
        else:
            unplaced += 1
    return unplaced
