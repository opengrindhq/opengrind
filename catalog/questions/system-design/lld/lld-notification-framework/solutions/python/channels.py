class Channel:
    """One way to reach a user, and how many of its next attempts will fail."""

    def __init__(self, name, interrupts):
        self.name = name
        self.interrupts = interrupts
        self.failures_left = 0

    def fail_next(self, count):
        self.failures_left = count

    def attempt(self):
        if self.failures_left > 0:
            self.failures_left -= 1
            return False
        return True


class Channels:
    """Every channel, in the order deliveries go out."""

    def __init__(self):
        self.in_order = []
        self.by_name = {}
        self.add("email", False)
        self.add("push", True)
        self.add("text", True)

    def add(self, name, interrupts):
        if not name or name in self.by_name:
            return False
        channel = Channel(name, interrupts)
        self.in_order.append(channel)
        self.by_name[name] = channel
        return True

    def get(self, name):
        return self.by_name.get(name)

    def fail_next(self, name, count):
        channel = self.by_name.get(name)
        if channel is not None and count >= 0:
            channel.fail_next(count)
