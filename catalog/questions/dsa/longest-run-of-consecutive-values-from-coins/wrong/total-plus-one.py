def get_maximum_consecutive(coins):
    # Wrong on purpose: assumes every amount up to the total can be made.
    return sum(coins) + 1
