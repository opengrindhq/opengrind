class AckQueue:
    """The callers waiting for their event to become durable, and the acknowledgements ready to be taken."""

    def __init__(self):
        self.waiting = {}
        self.ready = []

    def wait_for(self, thread, seq):
        if thread:
            self.waiting[seq] = thread

    def release(self, up_to):
        for seq in list(self.waiting):
            if seq <= up_to:
                self.ready.append(f"{self.waiting.pop(seq)}:{seq}")

    def take(self):
        taken = list(self.ready)
        self.ready.clear()
        return taken

    def drop(self):
        self.waiting.clear()
