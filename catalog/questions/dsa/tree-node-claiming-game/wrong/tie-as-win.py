def can_win(n, edges, start):
    # Wrong on purpose: a tie counts as a win for the first player.
    adj = [0] * n
    for a, b in edges:
        adj[a] |= 1 << b
        adj[b] |= 1 << a
    full = (1 << n) - 1
    memo = {}

    def value(mine, theirs, turn, passed):
        key = (mine, theirs, turn, passed)
        if key in memo:
            return memo[key]
        free = full & ~(mine | theirs)
        own = mine if turn == 0 else theirs
        reach = 0
        for i in range(n):
            if own >> i & 1:
                reach |= adj[i]
        moves = reach & free
        if free == 0 or (moves == 0 and passed):
            result = bin(mine).count('1') - bin(theirs).count('1')
        elif moves == 0:
            result = value(mine, theirs, 1 - turn, True)
        else:
            options = []
            for i in range(n):
                if moves >> i & 1:
                    if turn == 0:
                        options.append(value(mine | 1 << i, theirs, 1, False))
                    else:
                        options.append(value(mine, theirs | 1 << i, 0, False))
            result = max(options) if turn == 0 else min(options)
        memo[key] = result
        return result

    best = max(value(1 << v, 1 << start, 1, False) for v in range(n) if v != start)
    return best >= 0
