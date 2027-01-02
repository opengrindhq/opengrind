def longest_subsequence(s, k):
    # best[c] is the smallest value of c kept characters taken from the end of s. Anything above k is capped.
    cap = k + 1
    best = [0] + [cap] * len(s)
    longest = 0
    for i in range(len(s) - 1, -1, -1):
        # Go down in length so each step reads the length below it from before this character was added.
        for c in range(longest + 1, 0, -1):
            # A one with c - 1 kept characters after it. No weight past 2^31 can fit.
            weight = 1 << min(c - 1, 31)
            value = best[c - 1] + (weight if s[i] == "1" else 0)
            if value < best[c]:
                best[c] = value
                longest = max(longest, c)
    return longest
