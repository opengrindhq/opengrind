import heapq
from itertools import accumulate


def min_moves(nums, x, k):
    n = len(nums)
    # Cost of the block starting at s: the total distance of its values from their median.
    cost = [0] * (n - x + 1)
    # Each block value sits in the lower half (low, a max-heap stored negated) or the upper half (high).
    # Entries carry a version, so an old entry left behind by a move is ignored.
    low, high = [], []
    version = [0] * n
    side = [0] * n
    inside = [False] * n
    sizes = [0, 0]
    sums = [0, 0]

    def clean(heap, want):
        while heap:
            _, idx, ver = heap[0]
            if inside[idx] and side[idx] == want and version[idx] == ver:
                return
            heapq.heappop(heap)

    def place(idx, want):
        version[idx] += 1
        side[idx] = want
        if want == 0:
            heapq.heappush(low, (-nums[idx], idx, version[idx]))
        else:
            heapq.heappush(high, (nums[idx], idx, version[idx]))
        sizes[want] += 1
        sums[want] += nums[idx]

    def rebalance():
        half = (sizes[0] + sizes[1] + 1) // 2
        while sizes[0] > half:
            clean(low, 0)
            _, idx, _ = heapq.heappop(low)
            sizes[0] -= 1
            sums[0] -= nums[idx]
            place(idx, 1)
        while sizes[0] < half:
            clean(high, 1)
            _, idx, _ = heapq.heappop(high)
            sizes[1] -= 1
            sums[1] -= nums[idx]
            place(idx, 0)

    for i in range(n):
        clean(high, 1)
        inside[i] = True
        # A new value joins the upper half only when it is above the smallest value there.
        place(i, 1 if high and nums[i] > high[0][0] else 0)
        if i >= x:
            j = i - x
            inside[j] = False
            sizes[side[j]] -= 1
            sums[side[j]] -= nums[j]
        rebalance()
        if i >= x - 1:
            clean(low, 0)
            median = -low[0][0]
            cost[i - x + 1] = (median * sizes[0] - sums[0]) + (sums[1] - median * sizes[1])

    # best[i] is the fewest moves for the blocks chosen so far inside the first i positions. One more round
    # adds a block: it either ends at position i or is skipped, and a running minimum keeps the better one.
    INF = 1 << 62
    best = [0] * (n + 1)
    for _ in range(k):
        cand = [INF] * x + [a + b for a, b in zip(best, cost)]
        best = list(accumulate(cand, min))
    return best[n]
