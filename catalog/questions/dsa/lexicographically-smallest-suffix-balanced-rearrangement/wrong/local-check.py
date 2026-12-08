def balanced_rearrangement(s: str, k: int) -> str:
    # Wrong on purpose: the whole string is never checked, and each step only looks one move ahead.
    letters = sorted(set(s))
    state = [s.count(c) for c in letters]
    out = []
    while sum(state) > 0:
        for i, c in enumerate(letters):
            if state[i] > 0:
                state[i] -= 1
                if max(state) - min(state) <= k:
                    out.append(c)
                    break
                state[i] += 1
        else:
            return '-1'
    return ''.join(out)
