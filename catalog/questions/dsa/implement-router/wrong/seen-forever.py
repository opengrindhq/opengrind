from bisect import bisect_left, bisect_right
from collections import deque


class Router:
    # Wrong on purpose: a packet stays in the duplicate set after it is forwarded or dropped.
    def __init__(self, memory_limit):
        self.memory_limit = memory_limit
        self.queue = deque()
        self.stored = set()
        self.times = {}
        self.head = {}

    def add_packet(self, source, destination, timestamp):
        key = (source, destination, timestamp)
        if key in self.stored:
            return False
        if len(self.queue) == self.memory_limit:
            self._remove_oldest()
        self.queue.append(key)
        self.stored.add(key)
        if destination not in self.times:
            self.times[destination] = []
            self.head[destination] = 0
        self.times[destination].append(timestamp)
        return True

    def forward_packet(self):
        if not self.queue:
            return []
        return list(self._remove_oldest())

    def get_count(self, destination, start_time, end_time):
        times = self.times.get(destination)
        if times is None:
            return 0
        h = self.head[destination]
        return bisect_right(times, end_time, h) - bisect_left(times, start_time, h)

    def _remove_oldest(self):
        key = self.queue.popleft()
        self.head[key[1]] += 1
        return key
