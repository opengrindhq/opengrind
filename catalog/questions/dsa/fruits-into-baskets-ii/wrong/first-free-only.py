def num_of_unplaced_fruits(fruits: list[int], baskets: list[int]) -> int:
    # Wrong on purpose: only the first free basket is ever tried for a fruit.
    taken = [False] * len(baskets)
    unplaced = 0
    for fruit in fruits:
        first = next((j for j in range(len(baskets)) if not taken[j]), None)
        if first is not None and baskets[first] >= fruit:
            taken[first] = True
        else:
            unplaced += 1
    return unplaced
