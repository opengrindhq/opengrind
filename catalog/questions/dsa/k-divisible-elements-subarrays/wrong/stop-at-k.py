def count_distinct(nums, k, p):
    root = {}
    count = 0
    for start in range(len(nums)):
        node = root
        divisible = 0
        for end in range(start, len(nums)):
            x = nums[end]
            if x % p == 0:
                divisible += 1
                if divisible >= k:
                    break
            child = node.get(x)
            if child is None:
                child = {}
                node[x] = child
                count += 1
            node = child
    return count
