class EventEmitter:
    def __init__(self):
        # For each event, a dict from listener id to whether it is a once listener; dicts keep insertion order.
        self.listeners = {}

    def subscribe(self, event, listener_id):
        self.listeners.setdefault(event, {})[listener_id] = False

    def once(self, event, listener_id):
        self.listeners.setdefault(event, {})[listener_id] = True

    def off(self, event, listener_id):
        d = self.listeners.get(event, {})
        if listener_id in d:
            del d[listener_id]
            return True
        return False

    def emit(self, event):
        d = self.listeners.get(event, {})
        ran = list(d)
        for x in ran:
            if d[x]:
                del d[x]
        return ran

    def listener_count(self, event):
        return len(self.listeners.get(event, {}))
