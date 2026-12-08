def distance(nums):
    # Wrong on purpose: only the positions before each one are counted.
    seen = {}  # value -> (how many positions so far, sum of those positions)
    arr = []
    for i, value in enumerate(nums):
        count, total = seen.get(value, (0, 0))
        arr.append(i * count - total)
        seen[value] = (count + 1, total + i)
    return arr
