import heapq


class MaxStack:
    def __init__(self):
        self.values = []
        self.order = []  # ids in push order; removed ids may linger until they reach the top
        self.heap = []  # a max-heap of (value, id): largest value first, newest id first among equals
        self.gone = set()

    def push(self, x):
        i = len(self.values)
        self.values.append(x)
        self.order.append(i)
        heapq.heappush_max(self.heap, (x, i))

    def _trim_top(self):
        while self.order[-1] in self.gone:
            self.order.pop()

    def _trim_heap(self):
        while self.heap[0][1] in self.gone:
            heapq.heappop_max(self.heap)

    def top(self):
        self._trim_top()
        return self.values[self.order[-1]]

    def pop(self):
        self._trim_top()
        i = self.order.pop()
        self.gone.add(i)
        return self.values[i]

    def peek_max(self):
        self._trim_heap()
        return self.values[self.heap[0][1]]

    def pop_max(self):
        self._trim_heap()
        i = heapq.heappop_max(self.heap)[1]
        self.gone.add(i)
        return self.values[i]
