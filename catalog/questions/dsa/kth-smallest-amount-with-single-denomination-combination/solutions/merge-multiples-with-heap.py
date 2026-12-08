import heapq


def find_kth_smallest(coins: list[int], k: int) -> int:
    # The heap holds the next multiple of each coin, so its smallest entry is the next amount to make.
    heap = [(coin, coin) for coin in coins]
    heapq.heapify(heap)
    last = 0
    count = 0
    while True:
        value, coin = heapq.heappop(heap)
        heapq.heappush(heap, (value + coin, coin))
        if value != last:
            count += 1
            last = value
            if count == k:
                return value
