import heapq
from itertools import product


def k_smallest_pairs(nums1: list[int], nums2: list[int], k: int) -> list[list[int]]:
    best = heapq.nsmallest(k, product(nums1[:k], nums2[:k]), key=sum)
    return [list(pair) for pair in best]
