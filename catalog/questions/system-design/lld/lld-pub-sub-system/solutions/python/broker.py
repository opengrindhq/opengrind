from models import Mailbox
from topic import Topic


class Broker:
    """Keeps the topics and every subscriber's mailbox, and routes each message."""

    def __init__(self, capacity):
        self.capacity = max(1, capacity)
        self.topics = {}
        self.mailboxes = {}

    def subscribe(self, subscriber, topic, mode):
        if not subscriber or not topic:
            return False
        if topic not in self.topics:
            self.topics[topic] = Topic(topic)
        if subscriber not in self.mailboxes:
            self.mailboxes[subscriber] = Mailbox(self.capacity)
        return self.topics[topic].add(subscriber, self.mailboxes[subscriber], mode)

    def unsubscribe(self, subscriber, topic):
        found = self.topics.get(topic)
        return found is not None and found.remove(subscriber)

    def publish(self, topic, body):
        found = self.topics.get(topic)
        return 0 if found is None else found.publish(body)

    def poll(self, subscriber):
        box = self.mailboxes.get(subscriber)
        return None if box is None else box.take()

    def pending(self, subscriber):
        box = self.mailboxes.get(subscriber)
        return 0 if box is None else box.size()

    def dropped(self, subscriber):
        box = self.mailboxes.get(subscriber)
        return 0 if box is None else box.dropped
