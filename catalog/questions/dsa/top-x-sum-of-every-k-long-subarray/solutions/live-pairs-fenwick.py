def find_x_sum(nums: list[int], k: int, x: int) -> list[int]:
    n = len(nums)
    values = sorted(set(nums))
    index = {v: i for i, v in enumerate(values)}
    ids = [index[v] for v in nums]

    # Pass 1: every (count, value) pair a value takes while the window slides, lowest rank first.
    cnt = [0] * len(values)
    pairs = set()
    for i in range(n):
        if i >= k:
            cnt[ids[i - k]] -= 1
        cnt[ids[i]] += 1
        pairs.add((cnt[ids[i]], nums[i]))
    order = sorted(pairs)
    rank = {pair: r + 1 for r, pair in enumerate(order)}
    size = len(order)

    # Pass 2: a Fenwick tree over the ranks holds the live pairs: how many, and their count * value.
    tree_n = [0] * (size + 1)
    tree_s = [0] * (size + 1)
    place = [0] * len(values)  # the rank of each value's live pair, 0 when it isn't in the window
    live = 0
    total = 0
    cnt = [0] * len(values)

    def change(j: int, dn: int, ds: int) -> None:
        while j <= size:
            tree_n[j] += dn
            tree_s[j] += ds
            j += j & -j

    def set_count(v: int, new: int) -> None:
        nonlocal live, total
        old = cnt[v]
        if old:
            change(place[v], -1, -old * values[v])
            live -= 1
            total -= old * values[v]
        cnt[v] = new
        place[v] = rank[(new, values[v])] if new else 0
        if new:
            change(place[v], 1, new * values[v])
            live += 1
            total += new * values[v]

    top = 1  # the biggest power of two that is at most size
    while top * 2 <= size:
        top *= 2
    result = []
    for i in range(n):
        if i >= k:
            gone = ids[i - k]
            set_count(gone, cnt[gone] - 1)
        came = ids[i]
        set_count(came, cnt[came] + 1)
        if i < k - 1:
            continue
        drop = live - x
        if drop <= 0:
            result.append(total)
            continue
        # Walk down the tree to add up the lowest `drop` live pairs.
        pos, left, acc = 0, drop, 0
        step = top
        while step:
            nxt = pos + step
            if nxt <= size and tree_n[nxt] <= left:
                pos = nxt
                left -= tree_n[nxt]
                acc += tree_s[nxt]
            step //= 2
        result.append(total - acc)
    return result
