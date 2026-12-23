def find_shortest_sub_array(nums):
    first = {}
    last = {}
    count = {}
    for i, x in enumerate(nums):
        if x not in first:
            first[x] = i
        last[x] = i
        copies = count.get(x, 0) + 1
        count[x] = copies
    top = max(count.values())
    best = len(nums)
    for value in count:
        copies = count[value]
        start = first[value]
        end = last[value]
        length = end - start + 1
        if copies == top:
            best = min(best, length)
    return best
