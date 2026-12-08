def longest_subsequence(s, k):
    # best[c] is the smallest value of c kept characters taken from the end of s. Anything above k is capped.
    cap = k + 1
    best = [0] + [cap] * len(s)
    for ch in reversed(s):
        # Go down in length so each step reads the length below it from before this character was added.
        for c in range(len(s), 0, -1):
            prev = best[c - 1]
            if prev >= cap:
                continue
            value = prev + ((1 << (c - 1)) if ch == "1" else 0)
            if value < best[c]:
                best[c] = value
    return max(c for c in range(len(s) + 1) if best[c] <= k)
