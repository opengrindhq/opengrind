def get_maximum_consecutive(coins):
    reach = 1  # every amount below reach is makeable; zero comes from the empty choice
    for c in sorted(coins):
        if c > reach:
            break
        reach += c
    return reach
