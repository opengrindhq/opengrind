def number_of_alternating_groups(colors: list[int], queries: list[list[int]]) -> list[int]:
    n = len(colors)
    colors = list(colors)
    # A cut is a pair of neighbours with equal colours. Between cuts the ring splits into stretches of
    # alternating tiles; a stretch of length L holds max(0, L - size + 1) groups of `size` tiles.
    cut = [colors[p] == colors[(p + 1) % n] for p in range(n)]
    cut_tree = [0] * (n + 1)  # counts cuts by position
    # Stretch lengths: each slot packs (number of stretches) * 2^20 + (total length), both from one tree.
    SHIFT = 1 << 20
    len_tree = [0] * (n + 1)
    top = 1
    while top * 2 <= n:
        top *= 2

    def cut_add(p: int, d: int) -> None:
        i = p + 1
        while i <= n:
            cut_tree[i] += d
            i += i & -i

    def cut_prefix(p: int) -> int:  # cuts at positions below p
        s, i = 0, p
        while i > 0:
            s += cut_tree[i]
            i -= i & -i
        return s

    def cut_kth(k: int) -> int:  # position of the k-th cut, counting from 1
        pos, bit = 0, top
        while bit:
            if pos + bit <= n and cut_tree[pos + bit] < k:
                pos += bit
                k -= cut_tree[pos]
            bit >>= 1
        return pos

    def arc_add(length: int, sign: int) -> None:
        d = sign * (SHIFT + length)
        i = length
        while i <= n:
            len_tree[i] += d
            i += i & -i

    def arc_prefix(length: int) -> int:  # packed count and total of stretches up to this length
        s, i = 0, length
        while i > 0:
            s += len_tree[i]
            i -= i & -i
        return s

    def dist(a: int, b: int) -> int:  # tiles from cut a to cut b; a single cut spans the whole ring
        d = (b - a) % n
        return d if d else n

    m = 0  # number of cuts

    def insert_cut(p: int) -> None:
        nonlocal m
        if m == 0:
            arc_add(n, 1)
        else:
            k = cut_prefix(p)
            a = cut_kth(k) if k > 0 else cut_kth(m)
            k2 = cut_prefix(p + 1)
            b = cut_kth(k2 + 1) if k2 < m else cut_kth(1)
            arc_add(dist(a, b), -1)
            arc_add(dist(a, p), 1)
            arc_add(dist(p, b), 1)
        cut_add(p, 1)
        m += 1

    def remove_cut(p: int) -> None:
        nonlocal m
        cut_add(p, -1)
        m -= 1
        if m == 0:
            arc_add(n, -1)
            return
        k = cut_prefix(p)
        a = cut_kth(k) if k > 0 else cut_kth(m)
        k2 = cut_prefix(p + 1)
        b = cut_kth(k2 + 1) if k2 < m else cut_kth(1)
        arc_add(dist(a, p), -1)
        arc_add(dist(p, b), -1)
        arc_add(dist(a, b), 1)

    for p in range(n):
        if cut[p]:
            insert_cut(p)

    answers = []
    for q in queries:
        if q[0] == 1:
            size = q[1]
            if m == 0:
                answers.append(n)  # no cuts: every starting tile begins an alternating group
            else:
                packed = arc_prefix(size - 1)
                stretches_short = packed >> 20
                tiles_short = packed & (SHIFT - 1)
                stretches_long = m - stretches_short
                tiles_long = n - tiles_short
                answers.append(tiles_long - (size - 1) * stretches_long)
        else:
            idx, color = q[1], q[2]
            if colors[idx] != color:
                colors[idx] = color
                for p in ((idx - 1) % n, idx):
                    now = colors[p] == colors[(p + 1) % n]
                    if now != cut[p]:
                        cut[p] = now
                        if now:
                            insert_cut(p)
                        else:
                            remove_cut(p)
    return answers
