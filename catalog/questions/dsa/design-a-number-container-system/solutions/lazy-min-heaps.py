import heapq


class NumberContainers:
    def __init__(self):
        self.number_at = {}  # index -> the number it holds now
        self.heaps = {}      # number -> min-heap of indices that held it (some may be stale)

    def change(self, index, number):
        self.number_at[index] = number
        heapq.heappush(self.heaps.setdefault(number, []), index)

    def find(self, number):
        heap = self.heaps.get(number, [])
        while heap:
            top = heap[0]
            now = self.number_at[top]
            if now == number:
                return top
            heapq.heappop(heap)  # stale: this index holds something else now
        return -1
