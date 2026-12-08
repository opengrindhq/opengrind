# Wrong on purpose: judges each letter by its count in the whole string, not inside the run.
def longest_substring(s, k):
    totals = {}
    for ch in s:
        totals[ch] = totals.get(ch, 0) + 1
    good = {ch for ch in totals if totals[ch] >= k}
    best = run = 0
    for ch in s:
        run = run + 1 if ch in good else 0
        best = max(best, run)
    return best
