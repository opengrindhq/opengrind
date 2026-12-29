def count_collisions(directions):
    # Leading L cars and trailing R cars leave the road without meeting anything, so trim them.
    left, right = 0, len(directions)
    while left < right and directions[left] == "L":
        left += 1
    while right > left and directions[right - 1] == "R":
        right -= 1
    # Every moving car left in the middle crashes once, stops, and adds 1.
    count = 0
    for i in range(left, right):
        if directions[i] != "S":
            count += 1
    return count
