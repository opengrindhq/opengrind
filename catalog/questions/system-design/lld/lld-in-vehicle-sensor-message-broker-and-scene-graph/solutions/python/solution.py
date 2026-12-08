from broker import Broker
from scene import SceneGraph


class VehicleBus:
    """The class the tests call. It only passes calls along to the broker and the scene."""

    def __init__(self, capacity):
        self.broker = Broker(capacity)
        self.scene = SceneGraph()

    def subscribe(self, subscriber, topic):
        return self.broker.subscribe(subscriber, topic)

    def unsubscribe(self, subscriber, topic):
        return self.broker.unsubscribe(subscriber, topic)

    def publish(self, topic, seq, value):
        return self.broker.publish(topic, seq, value)

    def poll(self, subscriber):
        return self.broker.poll(subscriber)

    def pending(self, subscriber):
        return self.broker.pending(subscriber)

    def dropped(self, subscriber):
        return self.broker.dropped(subscriber)

    def set_priority(self, subscriber, level):
        return self.broker.set_priority(subscriber, level)

    def deliver(self, budget):
        return self.broker.deliver(budget)

    def update_object(self, object_id, value, ts):
        return self.scene.update(object_id, value, ts)

    def scene_version(self):
        return self.scene.version()

    def open_snapshot(self, reader):
        return self.scene.open(reader)

    def read(self, reader, object_id):
        return self.scene.read(reader, object_id)

    def read_latest(self, object_id):
        return self.scene.read_latest(object_id)

    def close_snapshot(self, reader):
        return self.scene.close(reader)

    def objects(self, reader):
        return self.scene.listing(reader)

    def set_latest_only(self, subscriber, enabled):
        return self.broker.set_latest_only(subscriber, enabled)
