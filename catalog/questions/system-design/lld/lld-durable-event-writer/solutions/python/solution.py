from codec import TextCodec
from journal import Journal


class EventWriter:
    """The class the tests call. It only passes calls along to the journal."""

    def __init__(self):
        self.journal = Journal(TextCodec())

    def append(self, payload):
        return self.journal.append("", payload)

    def sync(self):
        return self.journal.sync()

    def durable_count(self):
        return self.journal.durable_count()

    def read_log(self):
        return self.journal.read_log()

    def crash(self, torn_chars):
        self.journal.crash(torn_chars)

    def recover(self):
        return self.journal.recover()

    def damage(self, index):
        return self.journal.damage(index)

    def submit(self, thread, payload):
        return self.journal.append(thread, payload)

    def take_acks(self):
        return self.journal.take_acks()

    def set_batch(self, size):
        self.journal.set_batch(size)
