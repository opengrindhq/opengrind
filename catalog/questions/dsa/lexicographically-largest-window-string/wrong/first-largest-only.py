def largest_window_string(s: str) -> str:
    # Wrong on purpose: compares both sides, but only ever takes the leftmost largest letter.
    def best(l, r):
        if l > r:
            return ''
        i = s.index(max(s[l:r + 1]), l)
        return s[i] + max(best(i + 1, r), best(l, i - 1))

    return best(0, len(s) - 1)
