import heapq


def median_sliding_window(nums: list[int], k: int) -> list[float]:
    # Entries are (key, value, index), and heapq keeps the smallest key on top. low's key is the negated value, so its
    # largest value is on top.
    low: list[tuple[int, int, int]] = []   # the smaller half, a max-heap
    high: list[tuple[int, int, int]] = []  # the larger half, a min-heap
    side = [0] * len(nums)  # which heap each index is in: 0 = low, 1 = high
    low_live = 0            # how many numbers of the window are in low
    out: list[float] = []

    for i, x in enumerate(nums):
        left = max(0, i - k + 1)  # the window is left..i
        gone = i - k              # the index that just left the window
        dropped = None            # the last index thrown out of a heap in this pass
        moved = None              # the last index that changed halves in this pass
        if gone >= 0 and side[gone] == 0:
            low_live -= 1
        # An entry whose index has left the window stays buried until it reaches a top. Drop it there.
        while low and low[0][2] < left:
            dropped = heapq.heappop(low)[2]
        while high and high[0][2] < left:
            dropped = heapq.heappop(high)[2]
        if low_live and x <= low[0][1]:
            heapq.heappush(low, (-x, x, i))
            side[i] = 0
            low_live += 1
        else:
            heapq.heappush(high, (x, x, i))
            side[i] = 1

        want = (min(i + 1, k) + 1) // 2  # low holds the extra number of an odd window
        while True:
            while low and low[0][2] < left:
                dropped = heapq.heappop(low)[2]
            while high and high[0][2] < left:
                dropped = heapq.heappop(high)[2]
            if low_live > want:
                _, value, moved = heapq.heappop(low)
                low_live -= 1
                heapq.heappush(high, (value, value, moved))
                side[moved] = 1
            elif low_live < want:
                _, value, moved = heapq.heappop(high)
                heapq.heappush(low, (-value, value, moved))
                low_live += 1
                side[moved] = 0
            else:
                break

        if i >= k - 1:
            if k % 2:
                median = float(low[0][1])
            else:
                median = (low[0][1] + high[0][1]) / 2
            out.append(median)
    return out
