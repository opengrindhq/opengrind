class EventEmitter:
    def __init__(self):
        # For each event, the listener ids in the order added, and beside them a list of their once marks.
        self.ids = {}
        self.once_flags = {}

    def _add(self, event, listener_id, is_once):
        self.ids.setdefault(event, []).append(listener_id)
        self.once_flags.setdefault(event, []).append(is_once)

    def subscribe(self, event, listener_id):
        self._add(event, listener_id, False)

    def once(self, event, listener_id):
        self._add(event, listener_id, True)

    def off(self, event, listener_id):
        ids = self.ids.get(event)
        if not ids or listener_id not in ids:
            return False
        i = ids.index(listener_id)  # the earliest match
        del ids[i]
        del self.once_flags[event][i]
        return True

    def emit(self, event):
        ids = self.ids.get(event)
        if not ids:
            return []
        ran = list(ids)  # snapshot taken before any once listener is removed
        flags = self.once_flags[event]
        if True in flags:
            # Build the kept lists in one pass instead of deleting while walking.
            self.ids[event] = [x for x, f in zip(ids, flags) if not f]
            self.once_flags[event] = [False] * len(self.ids[event])
        return ran

    def listener_count(self, event):
        return len(self.ids.get(event, ()))
