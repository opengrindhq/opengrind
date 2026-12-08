import heapq


class MaxStack:
    def __init__(self):
        self.values = []
        self.order = []
        self.heap = []
        self.gone = set()

    def push(self, x):
        i = len(self.values)
        self.values.append(x)
        self.order.append(i)
        heapq.heappush(self.heap, (-x, -i))

    def _trim_top(self):
        while self.order[-1] in self.gone:
            self.order.pop()

    def _trim_heap(self):
        while -self.heap[0][1] in self.gone:
            heapq.heappop(self.heap)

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
        return self.values[-self.heap[0][1]]

    def pop_max(self):
        self._trim_heap()
        # Wrong: the removed value is not marked gone, so the stack still shows it.
        i = -heapq.heappop(self.heap)[1]
        return self.values[i]
