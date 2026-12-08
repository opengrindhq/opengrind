class BrowserHistory:
    def __init__(self, homepage):
        self.current = homepage
        self.behind = []
        self.ahead = []

    def visit(self, url):
        self.behind.append(self.current)
        self.current = url
        self.ahead = []

    def back(self, steps):
        for _ in range(min(steps, len(self.behind))):
            self.ahead.append(self.current)
            self.current = self.behind.pop()
        return self.current

    def forward(self, steps):
        for _ in range(min(steps, len(self.ahead))):
            self.behind.append(self.current)
            self.current = self.ahead.pop()
        return self.current
