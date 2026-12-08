def ways_to_build_rooms(prev_room):
    MOD = 10**9 + 7
    n = len(prev_room)
    children = [[] for _ in range(n)]
    for room in range(1, n):
        children[prev_room[room]].append(room)
    # Breadth-first order from room 0: every room comes after the room it is joined to.
    order = [0]
    for room in order:
        order.extend(children[room])
    # Going backwards, each room's subtree is complete before its own size is added to its parent.
    size = [1] * n
    for room in reversed(order):
        if room:
            size[prev_room[room]] += size[room]
    product = 1
    for s in size:
        product = product * s % MOD
    ways = 1
    for i in range(2, n + 1):
        ways = ways * i % MOD
    return ways * pow(product, MOD - 2, MOD) % MOD
