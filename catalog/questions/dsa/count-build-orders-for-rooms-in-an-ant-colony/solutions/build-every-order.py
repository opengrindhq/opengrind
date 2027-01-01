def ways_to_build_rooms(prev_room):
    MOD = 10**9 + 7
    n = len(prev_room)
    built = [False] * n
    built[0] = True
    order = [0]
    ways = 0

    def build():
        nonlocal ways
        if len(order) == n:
            number = ways + 1  # one more finished order
            ways = number
            return
        for room in range(1, n):
            # A room is ready once the room it is joined to is built.
            if not built[room] and built[prev_room[room]]:
                built[room] = True
                order.append(room)
                build()
                order.pop()
                built[room] = False

    build()
    return ways % MOD
