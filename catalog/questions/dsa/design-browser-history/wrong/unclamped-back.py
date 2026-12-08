class BrowserHistory:
    # Wrong on purpose: back never stops at the first page, so the position can go negative.
    def __init__(self, homepage):
        self.pages = [homepage]
        self.pos = 0

    def visit(self, url):
        del self.pages[self.pos + 1:]
        self.pages.append(url)
        self.pos += 1

    def back(self, steps):
        self.pos -= steps
        return self.pages[self.pos]

    def forward(self, steps):
        self.pos = min(len(self.pages) - 1, self.pos + steps)
        return self.pages[self.pos]
