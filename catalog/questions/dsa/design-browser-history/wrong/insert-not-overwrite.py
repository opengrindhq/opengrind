class BrowserHistory:
    # Wrong on purpose: a visit inserts the page instead of cutting off the pages ahead.
    def __init__(self, homepage):
        self.pages = [homepage]
        self.pos = 0

    def visit(self, url):
        self.pos += 1
        self.pages.insert(self.pos, url)

    def back(self, steps):
        self.pos = max(0, self.pos - steps)
        return self.pages[self.pos]

    def forward(self, steps):
        self.pos = min(len(self.pages) - 1, self.pos + steps)
        return self.pages[self.pos]
