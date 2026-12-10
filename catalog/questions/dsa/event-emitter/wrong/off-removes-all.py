class EventEmitter:
    def __init__(self):
        # For each event, its listeners in the order added: (id, is_once).
        self.listeners = {}

    def subscribe(self, event, listener_id):
        self.listeners.setdefault(event, []).append((listener_id, False))

    def once(self, event, listener_id):
        self.listeners.setdefault(event, []).append((listener_id, True))

    def off(self, event, listener_id):
        entries = self.listeners.get(event, [])
        kept = [e for e in entries if e[0] != listener_id]
        self.listeners[event] = kept
        return len(kept) < len(entries)

    def emit(self, event):
        entries = self.listeners.get(event, [])
        self.listeners[event] = [e for e in entries if not e[1]]
        return [x for x, _ in entries]

    def listener_count(self, event):
        return len(self.listeners.get(event, []))
