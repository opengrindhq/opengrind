def num_of_unplaced_fruits(fruits: list[int], baskets: list[int]) -> int:
    # Slip: a basket that has taken one fruit type stays open for the next.
    unplaced = 0
    for fruit in fruits:
        if all(capacity < fruit for capacity in baskets):
            unplaced += 1
    return unplaced
