class Logger:
    def __init__(self):
        self.last_printed = {}  # message -> the time it last printed

    def should_print_message(self, timestamp, message):
        last = self.last_printed.get(message)
        if last is not None:
            gap = timestamp - last
            if gap < 10:
                return False
        self.last_printed[message] = timestamp
        return True
