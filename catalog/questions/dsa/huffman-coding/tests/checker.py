import heapq


def _optimal_cost(freqs):
    heap = list(freqs)
    heapq.heapify(heap)
    total = 0
    while len(heap) > 1:
        a = heapq.heappop(heap)
        b = heapq.heappop(heap)
        total += a + b
        heapq.heappush(heap, a + b)
    return total


def check(args, expected, actual):
    freqs = args['freqs']
    if not isinstance(actual, list) or len(actual) != len(freqs):
        return False
    for code in actual:
        if not isinstance(code, str) or code == '' or any(ch not in '01' for ch in code):
            return False
    ordered = sorted(actual)
    for a, b in zip(ordered, ordered[1:]):
        if a == b or b.startswith(a):
            return False
    total = sum(f * len(code) for f, code in zip(freqs, actual))
    return total == _optimal_cost(freqs)
