class SmallestInfiniteSet:
    def __init__(self):
        self.next_free = 1  # smallest number never taken out of the infinite set
        self.back = set()   # numbers put back and not yet taken out

    def pop_smallest(self):
        if self.back:
            num = min(self.back)
            self.back.remove(num)
            return num
        num = self.next_free
        self.next_free += 1
        return num

    def add_back(self, num):
        # Numbers from next_free up are still in the set, so putting them back does nothing.
        if num < self.next_free:
            self.back.add(num)
