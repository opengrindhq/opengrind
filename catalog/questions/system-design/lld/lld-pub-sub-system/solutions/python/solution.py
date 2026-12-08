from broker import Broker
from modes import EveryMessage, LatestOnly


class PubSub:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self, capacity):
        self.broker = Broker(capacity)
        self.every_message = EveryMessage()
        self.latest_only = LatestOnly()

    def subscribe(self, subscriber, topic):
        return self.broker.subscribe(subscriber, topic, self.every_message)

    def subscribe_latest(self, subscriber, topic):
        return self.broker.subscribe(subscriber, topic, self.latest_only)

    def unsubscribe(self, subscriber, topic):
        return self.broker.unsubscribe(subscriber, topic)

    def publish(self, topic, message):
        return self.broker.publish(topic, message)

    def poll(self, subscriber):
        message = self.broker.poll(subscriber)
        return "" if message is None else message.text()

    def pending(self, subscriber):
        return self.broker.pending(subscriber)

    def dropped(self, subscriber):
        return self.broker.dropped(subscriber)
