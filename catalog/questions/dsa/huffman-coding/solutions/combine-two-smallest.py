import heapq


def huffman_codes(freqs: list[int]) -> list[str]:
    n = len(freqs)
    heap = [(weight, i) for i, weight in enumerate(freqs)]  # one piece per symbol
    heapq.heapify(heap)
    left = [0] * (2 * n)
    right = [0] * (2 * n)
    next_id = n  # ids below n are symbols, the rest are joins
    while len(heap) > 1:
        weight_a, a = heapq.heappop(heap)
        weight_b, b = heapq.heappop(heap)
        joined = weight_a + weight_b
        left[next_id] = a
        right[next_id] = b
        heapq.heappush(heap, (joined, next_id))
        next_id += 1
    codes = [''] * n
    stack = [(next_id - 1, '')]  # the last join is the root
    while stack:
        node, path = stack.pop()
        if node < n:
            codes[node] = path
        else:
            stack.append((left[node], path + '0'))
            stack.append((right[node], path + '1'))
    return codes
