class Logger:
    # Wrong on purpose: a message waits for more than 10 seconds, not 10.
    def __init__(self):
        self.last_printed = {}

    def should_print_message(self, timestamp, message):
        last = self.last_printed.get(message)
        if last is not None and timestamp - last <= 10:
            return False
        self.last_printed[message] = timestamp
        return True
