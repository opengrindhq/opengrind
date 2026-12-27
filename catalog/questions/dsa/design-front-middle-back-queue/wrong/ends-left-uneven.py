from collections import deque


class FrontMiddleBackQueue:
    def __init__(self):
        # The front part holds the first ceil(n / 2) items, so its last item is the middle.
        self.front = deque()
        self.back = deque()

    def _rebalance(self):
        if len(self.front) > len(self.back) + 1:
            self.back.appendleft(self.front.pop())
        elif len(self.front) < len(self.back):
            self.front.append(self.back.popleft())

    def push_front(self, val):
        self.front.appendleft(val)
        self._rebalance()

    def push_middle(self, val):
        if len(self.front) == len(self.back):
            self.front.append(val)
        else:
            # The old middle moves across the cut, and the new item takes its place.
            self.back.appendleft(self.front.pop())
            self.front.append(val)

    def push_back(self, val):
        self.back.append(val)
        self._rebalance()

    def pop_front(self):
        if not self.front:
            return -1
        # Wrong on purpose: the halves are not evened up after a pop at an end.
        return self.front.popleft()

    def pop_middle(self):
        if not self.front:
            return -1
        val = self.front.pop()
        self._rebalance()
        return val

    def pop_back(self):
        if self.back:
            val = self.back.pop()
        elif self.front:
            val = self.front.pop()
        else:
            return -1
        return val
