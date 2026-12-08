class Codec:
    def __init__(self):
        self.long_by_short = {}

    def encode(self, long_url):
        short_url = "tiny/" + str(len(self.long_by_short) + 1)
        self.long_by_short[short_url] = long_url
        return short_url

    def decode(self, short_url):
        return self.long_by_short[short_url]
