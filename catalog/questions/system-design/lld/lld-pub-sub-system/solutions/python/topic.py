from models import Message


class Subscription:
    """One subscriber following one topic: where its copies go, and how they enter."""

    def __init__(self, mailbox, mode):
        self.mailbox = mailbox
        self.mode = mode

    def deliver(self, message):
        self.mode.deliver(self.mailbox, message)


class Topic:
    """A named topic and the subscriptions that follow it now, in the order they came."""

    def __init__(self, name):
        self.name = name
        self.subscriptions = {}

    def add(self, subscriber, mailbox, mode):
        if subscriber in self.subscriptions:
            return False
        self.subscriptions[subscriber] = Subscription(mailbox, mode)
        return True

    def remove(self, subscriber):
        subscription = self.subscriptions.pop(subscriber, None)
        if subscription is None:
            return False
        subscription.mailbox.remove_topic(self.name)
        return True

    def publish(self, body):
        message = Message(self.name, body)
        for subscription in self.subscriptions.values():
            subscription.deliver(message)
        return len(self.subscriptions)
