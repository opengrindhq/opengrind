def balanced_rearrangement(s: str, k: int) -> str:
    letters = sorted(set(s))
    start = tuple(s.count(c) for c in letters)
    memo: dict[tuple[int, ...], bool] = {}

    def feasible(state: tuple[int, ...]) -> bool:
        if state in memo:
            return memo[state]
        remaining = sum(state)
        gap = max(state) - min(state)
        if gap > k:
            ok = False
        elif remaining == 0:
            ok = True
        else:
            ok = any(feasible(state[:i] + (state[i] - 1,) + state[i + 1:])
                     for i in range(len(state)) if state[i] > 0)
        memo[state] = ok
        return ok

    if not feasible(start):
        return '-1'
    out = []
    state = start
    for _ in range(len(s)):
        for i, c in enumerate(letters):
            if state[i] > 0:
                nxt = state[:i] + (state[i] - 1,) + state[i + 1:]
                can_finish = feasible(nxt)
                if can_finish:
                    out.append(c)
                    state = nxt
                    break
    return ''.join(out)
