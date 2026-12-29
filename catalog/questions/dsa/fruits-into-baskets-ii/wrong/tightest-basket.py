def num_of_unplaced_fruits(fruits: list[int], baskets: list[int]) -> int:
    # Wrong on purpose: takes the smallest free basket with room, not the leftmost one.
    taken = [False] * len(baskets)
    unplaced = 0
    for fruit in fruits:
        options = [j for j in range(len(baskets)) if not taken[j] and baskets[j] >= fruit]
        if options:
            taken[min(options, key=lambda j: baskets[j])] = True
        else:
            unplaced += 1
    return unplaced
