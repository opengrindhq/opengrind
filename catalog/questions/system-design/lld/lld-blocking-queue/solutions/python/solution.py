from channel import FOREVER, Channel


class BoundedQueue:
    """The class the tests call. It only passes calls along to the channel."""

    def __init__(self, capacity):
        self.channel = Channel(capacity)

    def put(self, thread, item):
        return self.channel.put(thread, item, 0, FOREVER)

    def take(self, thread):
        return self.channel.take(thread, 0, FOREVER)

    def size(self):
        return self.channel.size()

    def waiting_threads(self):
        return self.channel.waiting_threads()

    def woken(self):
        return self.channel.woken()

    def consistent(self):
        return self.channel.consistent()

    def put_timed(self, thread, item, now, timeout):
        return self.channel.put(thread, item, now, timeout)

    def take_timed(self, thread, now, timeout):
        return self.channel.take(thread, now, timeout)

    def advance(self, now):
        return self.channel.expire(now)

    def interrupt(self, thread):
        return self.channel.interrupt(thread)

    def close(self):
        self.channel.close()

    def is_closed(self):
        return self.channel.is_closed()
