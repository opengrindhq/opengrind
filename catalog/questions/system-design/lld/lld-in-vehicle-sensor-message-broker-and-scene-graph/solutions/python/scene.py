class Snapshot:
    """One version of the scene. It is never changed once made."""

    def __init__(self, version, values, stamps):
        self.version = version
        self.values = values
        self.stamps = stamps

    def with_object(self, object_id, value, ts):
        values = dict(self.values)
        stamps = dict(self.stamps)
        values[object_id] = value
        stamps[object_id] = ts
        return Snapshot(self.version + 1, values, stamps)

    def value_of(self, object_id):
        return self.values.get(object_id, -1)

    def listing(self):
        return [f'{key}={self.values[key]}' for key in sorted(self.values)]


class SceneGraph:
    """Swaps in a new snapshot for each applied update, and keeps the one each reader pinned."""

    def __init__(self):
        self.current = Snapshot(0, {}, {})
        self.pinned = {}

    def update(self, object_id, value, ts):
        if not object_id or value < 0 or ts < 0:
            return False
        held = self.current.stamps.get(object_id)
        if held is not None and ts <= held:
            return False
        self.current = self.current.with_object(object_id, value, ts)
        return True

    def version(self):
        return self.current.version

    def open(self, reader):
        if not reader or reader in self.pinned:
            return -1
        self.pinned[reader] = self.current
        return self.current.version

    def read(self, reader, object_id):
        snapshot = self.pinned.get(reader)
        return -1 if snapshot is None else snapshot.value_of(object_id)

    def read_latest(self, object_id):
        return self.current.value_of(object_id)

    def close(self, reader):
        return self.pinned.pop(reader, None) is not None

    def listing(self, reader):
        snapshot = self.pinned.get(reader)
        return [] if snapshot is None else snapshot.listing()
