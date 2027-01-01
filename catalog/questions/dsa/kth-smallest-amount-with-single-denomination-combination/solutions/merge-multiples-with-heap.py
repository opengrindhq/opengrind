import heapq


def find_kth_smallest(coins: list[int], k: int) -> int:
    # The heap holds the next multiple of each coin, so its smallest entry is the next amount to make.
    heap = [(coin, coin) for coin in coins]
    heapq.heapify(heap)
    last = 0
    taken = 0
    while True:
        value, coin = heapq.heappop(heap)
        following = value + coin
        heapq.heappush(heap, (following, coin))
        if value != last:  # an amount two coins share comes out twice in a row
            taken += 1
            last = value
            if taken == k:
                return value
