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
        for name, d in changes[t]:
            active[name] += d
            if active[name] == 0:
                del active[name]
        if idx + 1 < len(times) and active:
            nxt = times[idx + 1]
            out.append(f'{t} {nxt} ' + ','.join(sorted(active.elements())))
    return out
