def balanced_rearrangement(s: str, k: int) -> str:
    letters = sorted(set(s))
    left = {c: s.count(c) for c in letters}

    def is_good(order: str) -> bool:
        counts = {c: 0 for c in letters}
        for i in range(len(order) - 1, -1, -1):
            counts[order[i]] += 1
            gap = max(counts.values()) - min(counts.values())
            if gap > k:
                return False
        return True

    def place(order: str) -> str:
        if len(order) == len(s):
            return order if is_good(order) else ''
        for c in letters:
            if left[c] > 0:
                left[c] -= 1
                found = place(order + c)
                left[c] += 1
                if found:
                    return found
        return ''

    return place('') or '-1'
