def distance(nums):
    positions = {}
    for i, value in enumerate(nums):
        positions.setdefault(value, []).append(i)
    arr = [0] * len(nums)
    for group in positions.values():
        m = len(group)
        total = sum(group)
        before = 0  # the sum of the positions already passed in this group
        for p, i in enumerate(group):
            left = i * p - before
            right = (total - before - i) - i * (m - 1 - p)
            arr[i] = left + right
            before += i
    return arr
