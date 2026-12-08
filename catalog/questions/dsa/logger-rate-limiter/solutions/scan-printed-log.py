class Logger:
    def __init__(self):
        self.printed = []

    def should_print_message(self, timestamp, message):
        for t, m in self.printed:
            if m == message and timestamp - t < 10:
                return False
        self.printed.append((timestamp, message))
        return True
