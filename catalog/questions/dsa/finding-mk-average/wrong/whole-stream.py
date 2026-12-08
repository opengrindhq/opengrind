class MKAverage:
    # Wrong on purpose: it never forgets old numbers, so the answer covers the whole stream, not the last m.
    def __init__(self, m, k):
        self.m = m
        self.k = k
        self.stream = []

    def add_element(self, num):
        self.stream.append(num)

    def calculate_m_k_average(self):
        if len(self.stream) < self.m:
            return -1
        ordered = sorted(self.stream)
        kept = ordered[self.k:len(ordered) - self.k]
        return sum(kept) // len(kept)
