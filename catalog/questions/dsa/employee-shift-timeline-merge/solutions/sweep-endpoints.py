from collections import Counter


def shift_timeline(names: list[str], starts: list[int], ends: list[int]) -> list[str]:
    changes = {}
    for name, s, e in zip(names, starts, ends):
        changes.setdefault(s, []).append((name, 1))
        changes.setdefault(e, []).append((name, -1))
    active = Counter()
    out = []
    times = sorted(changes)
    for idx, t in enumerate(times):
        moves = changes[t]
        for who, d in moves:
            active[who] += d
            if active[who] == 0:
                del active[who]
        if idx + 1 < len(times):
            nxt = times[idx + 1]
            if active:
                out.append(f'{t} {nxt} ' + ','.join(sorted(active.elements())))
    return out
