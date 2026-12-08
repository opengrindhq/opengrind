import heapq


def longest_repeating(s: str, query_characters: str, query_indices: list[int]) -> list[int]:
    n = len(s)
    B = 256
    chars = list(s)
    # bnd[j] is 1 when a run starts at j; bnd[n] is an end marker. blk[b] is 1 when block b holds a marker.
    bnd = bytearray(n + 1)
    bnd[0] = 1
    bnd[n] = 1
    for j in range(1, n):
        if chars[j] != chars[j - 1]:
            bnd[j] = 1
    nb = n // B + 1
    blk = bytearray(nb)
    for b in range(nb):
        if 1 in bnd[b * B:min((b + 1) * B, n + 1)]:
            blk[b] = 1
    freq = [0] * (n + 2)
    st = 0
    for j in range(1, n + 1):
        if bnd[j]:
            freq[j - st] += 1
            st = j
    heap = [-L for L in range(1, n + 1) if freq[L] > 0]
    heapq.heapify(heap)

    def prev_marker(i):
        b = i // B
        r = bnd.rfind(1, b * B, i + 1)
        if r >= 0:
            return r
        bb = blk.rfind(1, 0, b)
        return bnd.rfind(1, bb * B, (bb + 1) * B)

    def next_marker(i):
        j = i + 1
        b = j // B
        r = bnd.find(1, j, min((b + 1) * B, n + 1))
        if r >= 0:
            return r
        bb = blk.find(1, b + 1)
        return bnd.find(1, bb * B, min((bb + 1) * B, n + 1))

    def set_marker(j, v):
        bnd[j] = v
        bb = j // B
        blk[bb] = 1 if 1 in bnd[bb * B:min((bb + 1) * B, n + 1)] else 0

    def runs_touching(lo, hi):
        res = []
        st = prev_marker(lo)
        while st <= hi:
            en = next_marker(st)
            res.append((st, en))
            if en >= n:
                break
            st = en
        return res

    answers = []
    for i, ch in zip(query_indices, query_characters):
        if chars[i] != ch:
            lo = i - 1 if i > 0 else 0
            hi = i + 1 if i + 1 < n else n - 1
            for st, en in runs_touching(lo, hi):
                freq[en - st] -= 1
            chars[i] = ch
            if i >= 1:
                set_marker(i, 1 if chars[i] != chars[i - 1] else 0)
            if i + 1 <= n - 1:
                set_marker(i + 1, 1 if chars[i + 1] != chars[i] else 0)
            for st, en in runs_touching(lo, hi):
                L = en - st
                if freq[L] == 0:
                    heapq.heappush(heap, -L)
                freq[L] += 1
        while freq[-heap[0]] == 0:
            heapq.heappop(heap)
        answers.append(-heap[0])
    return answers
