def minimum_buckets(hamsters):
    n = len(hamsters)
    food = [False] * n
    count = 0
    for i in range(n):
        if hamsters[i] != "H":
            continue
        if (i > 0 and food[i - 1]) or (i + 1 < n and food[i + 1]):
            continue
        # Slip: a hungry hamster takes the bucket on its left whenever that spot is free.
        if i > 0 and hamsters[i - 1] == ".":
            food[i - 1] = True
        elif i + 1 < n and hamsters[i + 1] == ".":
            food[i + 1] = True
        else:
            return -1
        count += 1
    return count
