def number_of_alternating_groups(colors: list[int], queries: list[list[int]]) -> list[int]:
    n = len(colors)
    colors = list(colors)
    # cut[p] is 1 when tile p and the tile after it have the same colour.
    cut = [int(colors[p] == colors[(p + 1) % n]) for p in range(n)]
    m = sum(cut)  # number of cuts
    kept = [0] * (n + 1)  # kept[length] is how many stretches have that many tiles
    for p in range(n):
        if cut[p]:
            length = 1  # walk back from this cut to the one before; a single cut finds itself after n tiles
            while not cut[(p - length) % n]:
                length += 1
            kept[length] += 1

    answers = []
    for q in queries:
        if q[0] == 1:
            size = q[1]
            if m == 0:
                answers.append(n)  # no cuts: every starting tile begins an alternating group
            else:
                stretches_long = tiles_long = 0
                for length in range(size, n + 1):
                    stretches_long += kept[length]
                    tiles_long += length * kept[length]
                tail = size - 1  # the last tiles of a stretch, too close to its end to start a group
                count = tiles_long - tail * stretches_long
                answers.append(count)
        else:
            idx, color = q[1], q[2]
            colors[idx] = color
            for p in ((idx - 1) % n, idx):
                now = int(colors[p] == colors[(p + 1) % n])
                if now == cut[p]:
                    continue
                others = m - cut[p]
                cut[p] = now
                sign = 1 if now else -1
                m += sign
                if others == 0:  # the only cut comes or goes: one stretch covers the ring
                    kept[n] += sign
                    continue
                a = (p - 1) % n  # the nearest cut behind
                while not cut[a]:
                    a = (a - 1) % n
                b = (p + 1) % n  # the nearest cut ahead
                while not cut[b]:
                    b = (b + 1) % n
                left, right = (p - a) % n, (b - p) % n
                whole = left + right
                kept[whole] -= sign
                kept[left] += sign
                kept[right] += sign
    return answers
