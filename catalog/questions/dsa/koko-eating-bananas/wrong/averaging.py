def min_eating_speed(piles, h):
    # Wrong on purpose: divides the total by the hours, ignoring that each heap wastes part of an hour.
    total = sum(piles)
    return max(1, (total + h - 1) // h)
