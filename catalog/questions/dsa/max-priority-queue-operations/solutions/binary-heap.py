def max_priority_queue_pops(kinds: list[int], values: list[int]) -> list[int]:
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
                while True:
                    left = 2 * i + 1
                    right = left + 1
                    big = i
                    if left < n and heap[left] > heap[big]:
                        big = left
                    if right < n and heap[right] > heap[big]:
                        big = right
                    if big == i:
                        break
                    heap[i], heap[big] = heap[big], heap[i]
                    i = big
    return out
