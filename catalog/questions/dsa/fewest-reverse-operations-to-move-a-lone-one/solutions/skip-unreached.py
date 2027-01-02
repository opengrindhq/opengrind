def min_reverse_operations(n, p, banned, k):
    # Cell q is index q // 2 in the list of cells that share its parity. Each list has a skip pointer per
    # index: following it jumps over cells that were already reached or are banned.
    size = [(n + 1) // 2, n // 2]
    skip = [list(range(size[0] + 1)), list(range(size[1] + 1))]

    def find(par, i):
        arr = skip[par]
        root = i
        while arr[root] != root:
            root = arr[root]
        while arr[i] != root:  # path compression
            arr[i], i = root, arr[i]
        return root

    def take(cell):
        skip[cell % 2][cell // 2] = cell // 2 + 1

    for c in banned:
        take(c)
    dist = [-1] * n
    dist[p] = 0
    take(p)
    order = [p]
    for q in order:
        moves = dist[q] + 1
        lo = max(0, q - k + 1)  # the first and last block that hold q
        hi = min(q, n - k)
        par = (k - 1 - q) % 2  # every landing cell of this cell has this parity
        first = 2 * lo + k - 1 - q
        last = 2 * hi + k - 1 - q
        first_idx = (first - par) // 2
        last_idx = (last - par) // 2
        j = find(par, first_idx)
        while j <= last_idx:
            cell = 2 * j + par
            dist[cell] = moves
            order.append(cell)
            take(cell)
            after = j + 1
            j = find(par, after)
    return dist
