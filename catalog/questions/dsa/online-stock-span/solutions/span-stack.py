class StockSpanner:
    def __init__(self):
        # Each entry is (price, span it covers). Prices strictly decrease from bottom to top.
        self.stack = []

    def next(self, price):
        span = 1
        # Runs that today covers are absorbed into today's run, so they are never needed again.
        while self.stack and self.stack[-1][0] <= price:
            days = self.stack.pop()[1]
            span += days
        self.stack.append((price, span))
        return span
