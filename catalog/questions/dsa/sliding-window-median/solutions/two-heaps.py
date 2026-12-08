import heapq


def median_sliding_window(nums: list[int], k: int) -> list[float]:
    # low: max-heap of the smaller half, stored as (-value, index); high: min-heap of the larger half, (value, index).
    low: list[tuple[int, int]] = []
    high: list[tuple[int, int]] = []
    side = [0] * len(nums)  # which heap each index is in: 0 = low, 1 = high
    low_live = 0            # window members counted in low
    out: list[float] = []

    for i, x in enumerate(nums):
        left = i - k + 1    # the window is indexes left..i
        if i >= k and side[i - k] == 0:
            low_live -= 1
        # Entries whose index has left the window stay buried until they reach a top; drop them there.
        while low and low[0][1] < left:
            heapq.heappop(low)
        while high and high[0][1] < left:
            heapq.heappop(high)
        if low_live and x <= -low[0][0]:
            heapq.heappush(low, (-x, i))
            side[i] = 0
            low_live += 1
        else:
            heapq.heappush(high, (x, i))
            side[i] = 1

        want = (min(i + 1, k) + 1) // 2
        while True:
            while low and low[0][1] < left:
                heapq.heappop(low)
            while high and high[0][1] < left:
                heapq.heappop(high)
            if low_live > want:
                v, j = heapq.heappop(low)
                low_live -= 1
                heapq.heappush(high, (-v, j))
                side[j] = 1
            elif low_live < want:
                v, j = heapq.heappop(high)
                heapq.heappush(low, (-v, j))
                low_live += 1
                side[j] = 0
            else:
                break

        if i >= k - 1:
            if k % 2:
                out.append(float(-low[0][0]))
            else:
                out.append((-low[0][0] + high[0][0]) / 2)
    return out
