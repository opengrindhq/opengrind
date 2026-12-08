def distribute_candies(candy_type):
    # Wrong on purpose: counts the types and forgets that only half the candies may be eaten.
    return len(set(candy_type))
