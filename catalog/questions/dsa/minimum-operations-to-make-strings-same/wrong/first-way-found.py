def next_strings(cur):
    # Every string one legal move away: jump left, slide left, slide right, jump right.
    blank = cur.index('_')
    made = []
    for step in (-2, -1, 1, 2):
        j = blank + step
        if j < 0 or j >= len(cur):
            continue
        if abs(step) == 2 and cur[blank + step // 2] == cur[j]:
            continue
        s = list(cur)
        s[blank], s[j] = s[j], s[blank]
        made.append(''.join(s))
    return made


def min_operations(initial: str, target: str) -> int:
    # Wrong on purpose: follows one line of moves as far as it goes and returns the first way it finds.
    if sorted(initial) != sorted(target):
        return -1
    seen = {initial}
    path = [initial]
    while path:
        cur = path[-1]
        if cur == target:
            return len(path) - 1
        fresh = [s for s in next_strings(cur) if s not in seen]
        if fresh:
            nxt = fresh[0]
            seen.add(nxt)
            path.append(nxt)
        else:
            path.pop()
    return -1
