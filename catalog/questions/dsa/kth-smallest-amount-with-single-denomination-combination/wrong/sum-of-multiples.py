def find_kth_smallest(coins: list[int], k: int) -> int:
    # Wrong on purpose: counts each coin's multiples and never removes the amounts that two coins share.
    low, high = 1, min(coins) * k
    while low < high:
        mid = (low + high) // 2
        if sum(mid // coin for coin in coins) >= k:
            high = mid
        else:
            low = mid + 1
    return low
