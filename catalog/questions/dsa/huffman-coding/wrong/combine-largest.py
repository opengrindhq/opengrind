import heapq


def huffman_codes(freqs: list[int]) -> list[str]:
    # Wrong on purpose: always join the two largest weights. Negated values turn the min-heap into a max-heap.
    n = len(freqs)
    heap = [(-f, i) for i, f in enumerate(freqs)]
    heapq.heapify(heap)
    children = {}
    next_id = n
    while len(heap) > 1:
        f1, a = heapq.heappop(heap)
        f2, b = heapq.heappop(heap)
        children[next_id] = (a, b)
        heapq.heappush(heap, (f1 + f2, next_id))
        next_id += 1
    codes = [''] * n
    stack = [(next_id - 1, '')]
    while stack:
        node, prefix = stack.pop()
        if node < n:
            codes[node] = prefix
        else:
            a, b = children[node]
            stack.append((a, prefix + '0'))
            stack.append((b, prefix + '1'))
    return codes
