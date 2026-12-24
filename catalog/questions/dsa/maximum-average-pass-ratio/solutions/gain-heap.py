import heapq


def max_average_ratio(classes: list[list[int]], extra_students: int) -> float:
    def gain(p: int, t: int) -> float:
        # How much a class's ratio rises if one more student joins and passes.
        return (p + 1) / (t + 1) - p / t

    n = len(classes)
    passes = [c[0] for c in classes]
    totals = [c[1] for c in classes]
    gains = [gain(passes[i], totals[i]) for i in range(n)]
    # A max-heap of classes by gain: heapq puts the smallest first, so each gain goes in negated.
    heap = [(-gains[i], i) for i in range(n)]
    heapq.heapify(heap)
    for _ in range(extra_students):
        _, i = heapq.heappop(heap)  # the class with the largest gain
        passes[i] += 1
        totals[i] += 1
        gains[i] = gain(passes[i], totals[i])  # the only gain that changed
        heapq.heappush(heap, (-gains[i], i))
    average = sum(passes[i] / totals[i] for i in range(n)) / n
    return average
