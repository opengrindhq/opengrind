class Logger:
    # Wrong on purpose: one clock shared by every message.
    def __init__(self):
        self.last = None

    def should_print_message(self, timestamp, message):
        if self.last is not None and timestamp - self.last < 10:
            return False
        self.last = timestamp
        return True
