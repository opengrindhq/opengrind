class Sampler:
    def __init__(self):
        pass

    def in_range(self, count):
        return all(1 <= rand7() <= 7 for _ in range(count))

    def distinct(self, count):
        return len({rand7() for _ in range(count)})
