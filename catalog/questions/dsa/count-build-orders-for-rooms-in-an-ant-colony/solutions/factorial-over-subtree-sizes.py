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
    # Going backwards, each room's size is complete before it is added to the room above it.
    size = [1] * n
    for room in reversed(order):
        if room:
            above = prev_room[room]
            size[above] += size[room]
    product = 1
    for i in range(n):
        product = product * size[i] % MOD
    ways = 1
    for count in range(2, n + 1):
        ways = ways * count % MOD
    # The modulus is prime, so raising to MOD - 2 gives the number that undoes multiplying by product.
    return ways * pow(product, MOD - 2, MOD) % MOD
