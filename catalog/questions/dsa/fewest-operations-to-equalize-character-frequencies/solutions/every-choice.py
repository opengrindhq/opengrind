def make_string_good(s: str) -> int:
    n = len(s)
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - 97] += 1
    present = [letter for letter in range(26) if counts[letter] > 0]
    best = n
    for f in range(1, n + 1):
        costs = []
        # Bit i of choice says whether the i-th present letter is kept at f or cleared.
        for choice in range(1, 1 << len(present)):
            cost, passed = 0, 0  # passed is how many the last letter can pass on
            for i, letter in enumerate(present):
                count = counts[letter]
                if i > 0 and present[i - 1] != letter - 1:
                    passed = 0  # not neighbours in the alphabet
                if choice >> i & 1:
                    short_by, extra = max(0, f - count), max(0, count - f)
                    cost, passed = cost + extra + short_by - min(passed, short_by), extra
                else:
                    cost, passed = cost + count, count
            costs.append(cost)
        cheapest = min(costs)
        best = min(best, cheapest)
    return best
