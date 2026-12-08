class StockSpanner:
    # Wrong on purpose: compares only with yesterday and reuses yesterday's span.
    def __init__(self):
        self.last_price = None
        self.last_span = 0

    def next(self, price):
        if self.last_price is not None and price >= self.last_price:
            span = self.last_span + 1
        else:
            span = 1
        self.last_price = price
        self.last_span = span
        return span
