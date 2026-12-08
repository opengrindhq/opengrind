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
        # An index that has been filled with something else is stale; drop it when it reaches the top.
        while heap and self.number_at[heap[0]] != number:
            heapq.heappop(heap)
        return heap[0] if heap else -1
