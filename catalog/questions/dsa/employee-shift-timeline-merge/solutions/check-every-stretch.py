def shift_timeline(names: list[str], starts: list[int], ends: list[int]) -> list[str]:
    times = sorted(set(starts + ends))
    out = []
    for idx in range(len(times) - 1):
        t, nxt = times[idx], times[idx + 1]
        covering = []
        for i in range(len(names)):
            if starts[i] <= t and nxt <= ends[i]:
                covering.append(i)
        if covering:
            working = sorted(names[i] for i in covering)
            out.append(f'{t} {nxt} ' + ','.join(working))
    return out
