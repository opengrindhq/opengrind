def find_shortest_sub_array(nums):
    first = {}
    last = {}
    count = {}
    for i, x in enumerate(nums):
        if x not in first:
            first[x] = i
        last[x] = i
        count[x] = count.get(x, 0) + 1
    top = max(count.values())
    return min(last[x] - first[x] + 1 for x in count if count[x] == top)
