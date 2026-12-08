def minimum_buckets(hamsters):
    n = len(hamsters)
    food = [False] * n
    count = 0
    for i in range(n):
        if hamsters[i] != "H":
            continue
        if (i > 0 and food[i - 1]) or (i + 1 < n and food[i + 1]):
            continue
        # A hungry hamster takes a bucket on its right if it can; that spot may feed the next one too.
        if i + 1 < n and hamsters[i + 1] == ".":
            food[i + 1] = True
        elif i > 0 and hamsters[i - 1] == ".":
            food[i - 1] = True
        else:
            return -1
        count += 1
    return count
