import heapq


def k_sum(nums: list[int], k: int) -> int:
    total = 0
    values = []
    for x in nums:
        if x > 0:
            total += x
        cost = abs(x)  # what the largest sum loses if we change our mind about x
        values.append(cost)
    values.sort()
    n = len(values)
    # Each heap entry is (drop, index of the largest value in the drop); the empty drop comes first.
    heap = [(0, -1)]
    answer = total
    for _ in range(k):
        drop, i = heapq.heappop(heap)
        answer = total - drop
        if i + 1 < n:
            value = values[i + 1]
            added = drop + value
            heapq.heappush(heap, (added, i + 1))
            if i >= 0:
                swapped = drop - values[i] + value
                heapq.heappush(heap, (swapped, i + 1))
    return answer
