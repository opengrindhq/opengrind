def delete_and_earn(nums):
    remaining = sorted(nums)
    earned = 0
    while remaining:
        v = remaining.pop()  # the largest value left
        earned += v
        remaining = [x for x in remaining if abs(x - v) != 1]
    return earned
