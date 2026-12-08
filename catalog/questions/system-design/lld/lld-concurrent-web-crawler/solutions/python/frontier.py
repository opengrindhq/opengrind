import threading
from collections import deque

WAIT = "wait"
DONE = "done"


class Frontier:
    """The shared state: pages claimed, the queue still to fetch, and who is fetching what, all behind one lock."""

    def __init__(self):
        self.lock = threading.Lock()
        self.visited = set()
        self.queue = deque()
        self.in_flight = {}

    def claim(self, url):
        """Adds the page and queues it, in one step, unless it was claimed before."""
        with self.lock:
            if url in self.visited:
                return False
            self.visited.add(url)
            self.queue.append(url)
            return True

    def take(self, worker):
        """The next page for this worker, or wait or done when the queue is empty."""
        with self.lock:
            if worker in self.in_flight:
                return ""
            if self.queue:
                url = self.queue.popleft()
                self.in_flight[worker] = url
                return url
            return WAIT if self.in_flight else DONE

    def current(self, worker):
        with self.lock:
            return self.in_flight.get(worker, "")

    def release(self, worker):
        with self.lock:
            self.in_flight.pop(worker, None)

    def busy(self, worker):
        with self.lock:
            return worker in self.in_flight

    def pending(self):
        with self.lock:
            return len(self.queue) + len(self.in_flight)

    def visited_sorted(self):
        with self.lock:
            return sorted(self.visited)
