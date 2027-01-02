def min_valid_strings(words: list[str], target: str) -> int:
    import heapq

    P1, P2, B1, B2 = 1000000007, 998244353, 131, 137
    n = len(target)
    # Hashes of every prefix of the target, under two moduli, and the powers of the base.
    h1, h2 = [0] * (n + 1), [0] * (n + 1)
    pw1, pw2 = [1] * (n + 1), [1] * (n + 1)
    for i, ch in enumerate(target):
        code = ord(ch)
        h1[i + 1] = (h1[i] * B1 + code) % P1
        h2[i + 1] = (h2[i] * B2 + code) % P2
        pw1[i + 1] = pw1[i] * B1 % P1
        pw2[i + 1] = pw2[i] * B2 % P2
    # The hash of every prefix of every word, joined into one number per prefix.
    known = set()
    longest = 0
    for word in words:
        longest = max(longest, len(word))
        a = b = 0
        for ch in word:
            a = (a * B1 + ord(ch)) % P1
            b = (b * B2 + ord(ch)) % P2
            known.add(a * P2 + b)

    # reach[i]: the longest valid piece that starts at position i. Shorter pieces from i are valid too,
    # so the lengths that work form a range that a binary search can find.
    reach = [0] * n
    for i in range(n):
        lo, hi = 0, min(longest, n - i)
        while lo < hi:
            mid = (lo + hi + 1) // 2
            stop = i + mid  # where a piece of mid letters ends
            a = (h1[stop] - h1[i] * pw1[mid]) % P1
            b = (h2[stop] - h2[i] * pw2[mid]) % P2
            if a * P2 + b in known:
                lo = mid
            else:
                hi = mid - 1
        reach[i] = lo

    # best[j]: fewest pieces that spell target[:j], or -1. A piece from i covers every end up to i + reach[i].
    best = [-1] * (n + 1)
    best[0] = 0
    heap = []  # (pieces needed to reach the start, last end that piece covers)
    for j in range(1, n + 1):
        i = j - 1
        end = i + reach[i]
        if best[i] >= 0 and reach[i] > 0:
            heapq.heappush(heap, (best[i], end))
        while heap and heap[0][1] < j:
            heapq.heappop(heap)
        if heap:
            best[j] = heap[0][0] + 1
    return best[n]
