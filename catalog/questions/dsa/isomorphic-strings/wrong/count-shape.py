def is_isomorphic(s, t):
    # Wrong on purpose: compares only how often each letter appears.
    def counts(text):
        tally = {}
        for c in text:
            tally[c] = tally.get(c, 0) + 1
        return sorted(tally.values())
    return counts(s) == counts(t)
