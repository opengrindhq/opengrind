def ways_to_build_rooms(prev_room):
    # Wrong on purpose: each room's size is its number of direct children plus one, not its whole subtree.
    MOD = 10**9 + 7
    n = len(prev_room)
    kids = [0] * n
    for room in range(1, n):
        kids[prev_room[room]] += 1
    product = 1
    for room in range(n):
        size = kids[room] + 1
        product = product * size % MOD
    ways = 1
    for i in range(2, n + 1):
        ways = ways * i % MOD
    return ways * pow(product, MOD - 2, MOD) % MOD
