import heapq

MOD = 10**9 + 7


def maximum_product(nums: list[int], k: int) -> int:
    heap = list(nums)
    heapq.heapify(heap)
    for _ in range(k):
        heapq.heapreplace(heap, heap[0] + 1)
    product = 1
    for x in heap:
        product = product * x % MOD
    return product
