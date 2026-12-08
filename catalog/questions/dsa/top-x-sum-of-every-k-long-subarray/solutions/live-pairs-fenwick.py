def find_x_sum(nums: list[int], k: int, x: int) -> list[int]:
    n = len(nums)
    values = sorted(set(nums))
    index = {v: i for i, v in enumerate(values)}
    ids = [index[v] for v in nums]

    # Pass 1: every (count, value) pair a value takes while the window slides, in x-sum order.
    cnt = [0] * len(values)
    pairs = set()
    for i in range(n):
        if i >= k:
            cnt[ids[i - k]] -= 1
        cnt[ids[i]] += 1
        pairs.add((cnt[ids[i]], ids[i]))
    order = sorted(pairs, key=lambda p: (p[0], values[p[1]]))
    rank = {p: r + 1 for r, p in enumerate(order)}
    size = len(order)

    # Pass 2: a Fenwick tree over the ranks marks which (count, value) pairs are live.
    tree_n = [0] * (size + 1)
    tree_s = [0] * (size + 1)
    live = 0
    total = 0
    cnt = [0] * len(values)

    def set_count(v: int, new: int) -> None:
        nonlocal live, total
        old = cnt[v]
        if old:
            change(rank[(old, v)], -1, -old * values[v])
            live -= 1
            total -= old * values[v]
        cnt[v] = new
        if new:
            change(rank[(new, v)], 1, new * values[v])
            live += 1
            total += new * values[v]

    def change(j: int, dn: int, ds: int) -> None:
        while j <= size:
            tree_n[j] += dn
            tree_s[j] += ds
            j += j & -j

    result = []
    for i in range(n):
        if i >= k:
            set_count(ids[i - k], cnt[ids[i - k]] - 1)
        set_count(ids[i], cnt[ids[i]] + 1)
        if i >= k - 1:
            drop = live - x
            if drop <= 0:
                result.append(total)
                continue
            # Walk down the tree to find the sum of the smallest `drop` live pairs.
            pos, left, acc = 0, drop, 0
            step = 1 << size.bit_length()
            while step:
                nxt = pos + step
                if nxt <= size and tree_n[nxt] <= left:
                    pos = nxt
                    left -= tree_n[nxt]
                    acc += tree_s[nxt]
                step >>= 1
            result.append(total - acc)
    return result
