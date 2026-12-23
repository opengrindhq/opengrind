def largest_divisible_subset(nums: list[int]) -> list[int]:
    values = sorted(nums)
    n = len(values)
    # size[i] is how many values the largest set ending at values[i] holds.
    # prev[i] is the position of the value just before it in that set, or -1.
    size = [1] * n
    prev = [-1] * n
    best, best_size = 0, 0
    for i in range(n):
        # Only a smaller value can divide values[i]. Find the one whose set is largest.
        before, before_size = -1, 0
        for j in range(i):
            if values[i] % values[j] == 0:
                if size[j] > before_size:
                    before, before_size = j, size[j]
        size[i] = before_size + 1
        prev[i] = before
        if size[i] > best_size:
            best, best_size = i, size[i]
    # Walk back from the end of the largest set.
    chain = []
    at = best
    while at != -1:
        chain.append(values[at])
        at = prev[at]
    return chain[::-1]
