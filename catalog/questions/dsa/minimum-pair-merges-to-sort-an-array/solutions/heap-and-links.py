import heapq


def minimum_pair_removal(nums: list[int]) -> int:
    n = len(nums)
    values = list(nums)
    prev = list(range(-1, n - 1))
    nxt = list(range(1, n + 1))
    nxt[n - 1] = -1
    alive = [True] * n

    # Out-of-order neighbouring pairs, counted as they change.
    bad = sum(1 for i in range(n - 1) if values[i] > values[i + 1])
    # Entries are (sum, left index), so ties go to the leftmost pair.
    heap = [(values[i] + values[i + 1], i) for i in range(n - 1)]
    heapq.heapify(heap)

    operations = 0
    while bad > 0:
        total, i = heapq.heappop(heap)
        j = nxt[i]
        # Skip entries whose left element was merged away, or whose sum has changed since it was pushed.
        if not alive[i] or j == -1 or values[i] + values[j] != total:
            continue
        p, q = prev[i], nxt[j]
        if p != -1 and values[p] > values[i]:
            bad -= 1
        if values[i] > values[j]:
            bad -= 1
        if q != -1 and values[j] > values[q]:
            bad -= 1
        values[i] = total
        alive[j] = False
        nxt[i] = q
        if q != -1:
            prev[q] = i
        if p != -1 and values[p] > values[i]:
            bad += 1
        if q != -1 and values[i] > values[q]:
            bad += 1
        if p != -1:
            heapq.heappush(heap, (values[p] + values[i], p))
        if q != -1:
            heapq.heappush(heap, (values[i] + values[q], i))
        operations += 1
    return operations
