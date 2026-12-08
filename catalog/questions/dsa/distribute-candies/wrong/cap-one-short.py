def distribute_candies(candy_type):
    # Wrong on purpose: takes one candy fewer than half.
    return min(len(set(candy_type)), len(candy_type) // 2 - 1)
