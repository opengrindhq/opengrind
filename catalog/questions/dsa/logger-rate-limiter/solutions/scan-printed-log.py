class Logger:
    def __init__(self):
        self.printed = []  # every print so far, as (time, message), oldest first

    def should_print_message(self, timestamp, message):
        for i in range(len(self.printed)):
            printed_at, text = self.printed[i]
            gap = timestamp - printed_at
            if text == message and gap < 10:
                return False
        self.printed.append((timestamp, message))
        return True
