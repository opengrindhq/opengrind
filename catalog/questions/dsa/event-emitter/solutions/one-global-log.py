class EventEmitter:
    def __init__(self):
        # Every listener of every event, in the order added: [event, id, is_once].
        self.log = []

    def subscribe(self, event, listener_id):
        self.log.append([event, listener_id, False])

    def once(self, event, listener_id):
        self.log.append([event, listener_id, True])

    def off(self, event, listener_id):
        for i, (name, x, _) in enumerate(self.log):
            if name == event and x == listener_id:
                del self.log[i]
                return True
        return False

    def emit(self, event):
        ran = [x for name, x, _ in self.log if name == event]
        if ran:
            self.log = [e for e in self.log if not (e[0] == event and e[2])]
        return ran

    def listener_count(self, event):
        return sum(1 for e in self.log if e[0] == event)
