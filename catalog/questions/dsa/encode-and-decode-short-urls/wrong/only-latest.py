class Codec:
    # Wrong on purpose: remembers only the most recent URL, so every short string decodes to it.
    def __init__(self):
        self.last = ""

    def encode(self, long_url):
        self.last = long_url
        return "tiny/1"

    def decode(self, short_url):
        return self.last
