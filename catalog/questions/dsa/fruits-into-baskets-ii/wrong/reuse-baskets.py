def num_of_unplaced_fruits(fruits: list[int], baskets: list[int]) -> int:
    # Wrong on purpose: a basket is never marked as taken, so several fruit types can share it.
    unplaced = 0
    for fruit in fruits:
        if not any(capacity >= fruit for capacity in baskets):
            unplaced += 1
    return unplaced
