from bloom import Filter
from sizing import Sizing


class BloomFilter:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self, bits, hashes):
        self.filter = Filter(bits, hashes)

    def add(self, item):
        return self.filter.add(item) > 0

    def might_contain(self, item):
        return self.filter.might_contain(item)

    def bits_set(self):
        return self.filter.bits_set()

    def begin_add(self, thread, item):
        return self.filter.begin(thread, item)

    def finish_add(self, thread):
        return self.filter.finish(thread)

    def retries(self):
        return self.filter.retries()

    def false_alarm_ppm(self):
        return self.filter.false_alarm_ppm()

    def suggest_hashes(self, bits, items):
        return Sizing.suggest_hashes(bits, items)

    def set_hashing(self, name):
        return self.filter.set_hashing(name)
