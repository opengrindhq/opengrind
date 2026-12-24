class BrowserHistory:
    def __init__(self, homepage):
        self.current = homepage
        # The nearest page is on top of each stack.
        self.behind = []
        self.ahead = []

    def visit(self, url):
        self.behind.append(self.current)
        self.current = url
        self.ahead = []

    def back(self, steps):
        moves = min(steps, len(self.behind))
        for _ in range(moves):
            self.ahead.append(self.current)
            self.current = self.behind.pop()
        return self.current

    def forward(self, steps):
        moves = min(steps, len(self.ahead))
        for _ in range(moves):
            self.behind.append(self.current)
            self.current = self.ahead.pop()
        return self.current
