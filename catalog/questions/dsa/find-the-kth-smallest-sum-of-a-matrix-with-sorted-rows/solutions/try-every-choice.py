import heapq
import itertools


def kth_smallest(mat, k):
    kept = []  # the smallest sums so far, negated so the largest of them comes out first
    for choice in itertools.product(*mat):
        total = sum(choice)
        heapq.heappush(kept, -total)
        if len(kept) > k:
            heapq.heappop(kept)  # one too many: drop the largest
        largest = -kept[0]
    return largest
