def count_collisions(directions):
    # Leading L cars and trailing R cars leave the road without meeting anything, so trim them.
    left, right = 0, len(directions)
    while left < right and directions[left] == "L":
        left += 1
    while right > left and directions[right - 1] == "R":
        right -= 1
    middle = directions[left:right]
    # Every moving car left in the middle takes part in exactly one collision.
    return len(middle) - middle.count("S")
