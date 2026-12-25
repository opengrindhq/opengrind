def max_priority_queue_pops(kinds: list[int], values: list[int]) -> list[int]:
    # Wrong on purpose: a sinking value is compared only with its left child.
    heap = []
    out = []
    for kind, x in zip(kinds, values):
        if kind == 1:
            heap.append(x)
            i = len(heap) - 1
            while i > 0:
                parent = (i - 1) // 2
                if heap[parent] >= heap[i]:
                    break
                heap[parent], heap[i] = heap[i], heap[parent]
                i = parent
        elif not heap:
            out.append(-1)
        else:
            out.append(heap[0])
            last = heap.pop()
            if heap:
                heap[0] = last
                i = 0
                n = len(heap)
                while 2 * i + 1 < n:
                    left = 2 * i + 1
                    if heap[left] > heap[i]:
                        heap[i], heap[left] = heap[left], heap[i]
                        i = left
                    else:
                        break
    return out
