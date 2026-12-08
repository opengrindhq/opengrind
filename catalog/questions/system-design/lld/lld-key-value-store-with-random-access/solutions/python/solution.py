from store import Store


class KeyValueStore:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.store = Store()

    def create(self, key):
        return self.store.create(key)

    def add_field(self, key, field, kind):
        return self.store.add_field(key, field, kind)

    def write_at(self, key, field, position, data):
        target = self.store.field(key, field)
        return target is not None and target.write(position, data)

    def read_at(self, key, field, position, count):
        target = self.store.field(key, field)
        return "" if target is None else target.read(position, count)

    def size(self, key, field):
        target = self.store.field(key, field)
        return -1 if target is None else target.size()

    def increment(self, key, field, delta):
        target = self.store.field(key, field)
        return -1 if target is None else target.increment(delta)

    def apply(self, ops):
        return self.store.apply(ops)
