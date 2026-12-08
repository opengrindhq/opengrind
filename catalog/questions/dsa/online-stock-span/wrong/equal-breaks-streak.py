class StockSpanner:
    # Wrong on purpose: an earlier price equal to today's is treated as a higher one, so the run stops there.
    def __init__(self):
        self.stack = []

    def next(self, price):
        span = 1
        while self.stack and self.stack[-1][0] < price:
            span += self.stack.pop()[1]
        self.stack.append((price, span))
        return span
