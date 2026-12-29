import heapq


def min_moves(nums: list[int], x: int, k: int) -> int:
    n = len(nums)
    # Entries are (key, value, index, version), and heapq keeps the smallest key on top. low's key is the negated
    # value, so its largest value is on top.
    low: list[tuple[int, int, int, int]] = []   # the smaller half of the block
    high: list[tuple[int, int, int, int]] = []  # the larger half of the block
    side = [0] * n          # which half each index is in: 0 = low, 1 = high
    inside = [False] * n    # whether each index is in the block now
    version = [0] * n       # how often each index was placed: only its newest entry counts
    sizes = [0, 0]          # how many numbers of the block are in each half
    sums = [0, 0]           # and what they add up to

    def clean(heap, want):
        # Throws away entries that no longer count, until the top is one that does.
        while heap:
            _, _, idx, ver = heap[0]
            if inside[idx] and side[idx] == want and version[idx] == ver:
                return
            heapq.heappop(heap)

    def place(idx, want):
        version[idx] += 1
        side[idx] = want
        if want == 0:
            heapq.heappush(low, (-nums[idx], nums[idx], idx, version[idx]))
        else:
            heapq.heappush(high, (nums[idx], nums[idx], idx, version[idx]))
        sizes[want] += 1
        sums[want] += nums[idx]

    def rebalance():
        # low holds half of the block, rounded up. Returns the index that changed halves, if one did.
        crossed = None
        half = (sizes[0] + sizes[1] + 1) // 2
        while sizes[0] > half:
            clean(low, 0)
            _, value, crossed, _ = heapq.heappop(low)
            sizes[0] -= 1
            sums[0] -= value
            place(crossed, 1)
        while sizes[0] < half:
            clean(high, 1)
            _, value, crossed, _ = heapq.heappop(high)
            sizes[1] -= 1
            sums[1] -= value
            place(crossed, 0)
        return crossed

    # cost[start]: the fewest moves that make the block starting there equal.
    cost = []
    for i in range(n):
        gone = i - x  # the index that leaves the block
        clean(high, 1)
        inside[i] = True
        # A new value joins the larger half only when it is above the smallest value there.
        place(i, 1 if high and nums[i] > high[0][1] else 0)
        if gone >= 0:
            inside[gone] = False
            sizes[side[gone]] -= 1
            sums[side[gone]] -= nums[gone]
        moved = rebalance()
        if i >= x - 1:
            clean(low, 0)
            median = low[0][1]
            up = median * sizes[0] - sums[0]    # moves that raise the smaller half
            down = sums[1] - median * sizes[1]  # moves that lower the larger half
            cost.append(up + down)

    # best[end]: the fewest moves for the blocks chosen so far, all inside the first `end` numbers.
    INF = float("inf")
    best = [0] * (n + 1)
    for used in range(1, k + 1):
        cur = [INF] * (n + 1)
        for end in range(x, n + 1):
            # Leave number end - 1 out, or end a block there and put the others in front of it.
            cur[end] = min(cur[end - 1], best[end - x] + cost[end - x])
        best = cur
    return best[n]
