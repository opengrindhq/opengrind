class Skiplist:
    # Wrong on purpose: a set keeps one entry per value, so a repeated add is lost on the first erase.
    def __init__(self):
        self.values = set()

    def search(self, target):
        return target in self.values

    def add(self, num):
        self.values.add(num)

    def erase(self, num):
        if num in self.values:
            self.values.remove(num)
            return True
        return False
