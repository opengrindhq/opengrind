def count_longest_increasing(nums):
    n = len(nums)
    length = [1] * n  # the longest rising run that ends at each position
    ways = [1] * n  # how many runs of that length end there
    for i in range(n):
        before = []  # positions that can come just before i in a longest run ending at i
        for j in range(i):
            if nums[j] < nums[i]:
                if length[j] + 1 > length[i]:
                    length[i] = length[j] + 1
                    before = [j]
                elif length[j] + 1 == length[i]:
                    before.append(j)
        if before:
            ways[i] = sum(ways[j] for j in before)
    best = max(length)
    return sum(ways[i] for i in range(n) if length[i] == best)
