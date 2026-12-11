class EventEmitter:
    def __init__(self):
        # For each event, its listeners in the order added: [id, is_once].
        self.listeners = {}

    def subscribe(self, event, listener_id):
        self.listeners.setdefault(event, []).append([listener_id, False])

    def once(self, event, listener_id):
        self.listeners.setdefault(event, []).append([listener_id, True])

    def off(self, event, listener_id):
        entries = self.listeners.get(event, [])
        for i, (x, _) in enumerate(entries):
            if x == listener_id:
                del entries[i]
                return True
        return False

    def emit(self, event):
        entries = self.listeners.get(event, [])
        ran = [x for x, _ in entries]
        for i, (_, is_once) in enumerate(entries):
            if is_once:
                del entries[i]
        return ran

    def listener_count(self, event):
        return len(self.listeners.get(event, []))
