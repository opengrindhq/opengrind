def minimum_buckets(hamsters):
    n = len(hamsters)
    food = [False] * n
    count = 0
    for i in range(n):
        fed = hamsters[i] == "H" and ((i > 0 and food[i - 1]) or (i + 1 < n and food[i + 1]))
        if hamsters[i] != "H" or fed:
            continue
        # A hungry hamster takes a bucket on its right if it can; that spot may feed the next one too.
        if i + 1 < n and hamsters[i + 1] == ".":
            spot = i + 1
        elif i > 0 and hamsters[i - 1] == ".":
            spot = i - 1
        else:
            return -1
        food[spot] = True
        count += 1
    return count
