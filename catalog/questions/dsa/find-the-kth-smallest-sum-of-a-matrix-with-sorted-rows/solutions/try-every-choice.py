import heapq
import itertools


def kth_smallest(mat, k):
    return heapq.nsmallest(k, (sum(choice) for choice in itertools.product(*mat)))[-1]
