LETTERS = "IOTSZJL"


class SeededRandom:
    """The same numbers from the same seed, in every language: state = (state * 1103515245 + 12345) mod 2^31."""

    def __init__(self, seed):
        self.state = seed

    def below(self, bound):
        self.state = (self.state * 1103515245 + 12345) % 2147483648
        return self.state % bound


class PieceBag:
    """Deals the seven shapes in bags: each bag holds every shape once, shuffled, so no shape waits long."""

    def __init__(self, seed):
        self.random = SeededRandom(seed)
        self.queue = []

    def refill(self):
        bag = list(LETTERS)
        for i in range(len(bag) - 1, 0, -1):
            j = self.random.below(i + 1)
            bag[i], bag[j] = bag[j], bag[i]
        self.queue.extend(bag)

    def take(self):
        if not self.queue:
            self.refill()
        return self.queue.pop(0)

    def peek(self):
        if not self.queue:
            self.refill()
        return self.queue[0]
