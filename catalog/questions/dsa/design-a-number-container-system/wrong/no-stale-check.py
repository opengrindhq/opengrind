import heapq


class NumberContainers:
    # Wrong on purpose: never checks whether the top index still holds the number.
    def __init__(self):
        self.heaps = {}

    def change(self, index, number):
        heapq.heappush(self.heaps.setdefault(number, []), index)

    def find(self, number):
        heap = self.heaps.get(number)
        return heap[0] if heap else -1
