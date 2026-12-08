from collections import deque

from waiting import NO_DEADLINE, WaitList, Waiter, WakeLog

OK = "OK"
WAITING = "WAITING"
TIMEOUT = "TIMEOUT"
CLOSED = "CLOSED"
BAD = "BAD"
FOREVER = 9223372036854775807  # a timeout that means no deadline
ITEM_CHARS = set("abcdefghijklmnopqrstuvwxyz0123456789")


class Channel:
    """Holds the items and the two waiting lists, and keeps them consistent."""

    def __init__(self, capacity):
        self.capacity = max(1, capacity)
        self.items = deque()
        self.producers = WaitList()
        self.consumers = WaitList()
        self.log = WakeLog()
        self.closed = False
        self.next_seq = 1

    @staticmethod
    def valid_item(item):
        return len(item) > 0 and all(c in ITEM_CHARS for c in item)

    def put(self, thread, item, now, timeout):
        if not thread or not Channel.valid_item(item) or self._is_waiting(thread):
            return BAD
        if self.closed:
            return CLOSED
        consumer = self.consumers.poll()
        if consumer is not None:
            self.log.add(f"{consumer.thread} got {item}")
            return OK
        if len(self.items) < self.capacity:
            self.items.append(item)
            return OK
        if timeout <= 0:
            return TIMEOUT
        self.producers.add(Waiter(thread, item, self._next(), self._deadline(now, timeout)))
        return WAITING

    def take(self, thread, now, timeout):
        if not thread or self._is_waiting(thread):
            return BAD
        if self.items:
            item = self.items.popleft()
            producer = self.producers.poll()
            if producer is not None:
                self.items.append(producer.item)
                self.log.add(f"{producer.thread} stored")
            return item
        if self.closed:
            return CLOSED
        if timeout <= 0:
            return TIMEOUT
        self.consumers.add(Waiter(thread, None, self._next(), self._deadline(now, timeout)))
        return WAITING

    def size(self):
        return len(self.items)

    def waiting_threads(self):
        return self._names(self.producers.all() + self.consumers.all())

    def woken(self):
        return self.log.drain()

    def consistent(self):
        if len(self.items) > self.capacity:
            return False
        if not self.consumers.is_empty() and self.items:
            return False
        if not self.producers.is_empty() and len(self.items) < self.capacity:
            return False
        if self.closed and not (self.producers.is_empty() and self.consumers.is_empty()):
            return False
        return True

    def expire(self, now):
        return self._names(self.producers.expire(now) + self.consumers.expire(now))

    def interrupt(self, thread):
        removed = self.producers.remove(thread)
        if removed is None:
            removed = self.consumers.remove(thread)
        return removed is not None

    def close(self):
        if self.closed:
            return
        self.closed = True
        for waiter in self._in_order(self.producers.drain() + self.consumers.drain()):
            self.log.add(f"{waiter.thread} {'refused' if waiter.item is not None else 'closed'}")

    def is_closed(self):
        return self.closed

    def _is_waiting(self, thread):
        return self.producers.has(thread) or self.consumers.has(thread)

    def _next(self):
        seq = self.next_seq
        self.next_seq += 1
        return seq

    @staticmethod
    def _deadline(now, timeout):
        return NO_DEADLINE if timeout == FOREVER else now + timeout

    @staticmethod
    def _in_order(waiters):
        return sorted(waiters, key=lambda w: w.seq)

    @staticmethod
    def _names(waiters):
        return [w.thread for w in Channel._in_order(waiters)]
