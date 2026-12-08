from messages import Message, Subscriber


class Broker:
    """Owns the subscribers and the last sequence number of each topic, so stale readings stop here."""

    def __init__(self, capacity):
        self.capacity = max(1, capacity)
        self.last_seq = {}
        # In the order they first subscribed, which breaks ties in deliver.
        self.subscribers = {}

    def subscribe(self, name, topic):
        if not name or not topic:
            return False
        sub = self.subscribers.get(name)
        if sub is None:
            sub = Subscriber(name, self.capacity)
            self.subscribers[name] = sub
        if topic in sub.topics:
            return False
        sub.topics.add(topic)
        return True

    def unsubscribe(self, name, topic):
        sub = self.subscribers.get(name)
        if sub is None or topic not in sub.topics:
            return False
        sub.topics.remove(topic)
        return True

    def publish(self, topic, seq, value):
        if not topic or seq <= self.last_seq.get(topic, 0):
            return -1
        self.last_seq[topic] = seq
        message = Message(topic, seq, value)
        reached = 0
        for sub in self.subscribers.values():
            if topic in sub.topics:
                sub.offer(message)
                reached += 1
        return reached

    def poll(self, name):
        sub = self.subscribers.get(name)
        message = None if sub is None else sub.take()
        return '' if message is None else message.text()

    def pending(self, name):
        sub = self.subscribers.get(name)
        return 0 if sub is None else sub.pending()

    def dropped(self, name):
        sub = self.subscribers.get(name)
        return 0 if sub is None else sub.dropped

    def set_priority(self, name, level):
        sub = self.subscribers.get(name)
        if sub is None:
            return False
        sub.priority = level
        return True

    def set_latest_only(self, name, enabled):
        sub = self.subscribers.get(name)
        if sub is None:
            return False
        sub.latest_only = enabled
        return True

    def deliver(self, budget):
        out = []
        for _ in range(budget):
            best = None
            for sub in self.subscribers.values():
                if sub.pending() > 0 and (best is None or sub.priority > best.priority):
                    best = sub
            if best is None:
                break
            out.append(best.name + ' ' + best.take().text())
        return out
