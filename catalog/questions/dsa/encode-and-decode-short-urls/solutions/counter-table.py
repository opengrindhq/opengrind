class Codec:
    def __init__(self):
        self.long_by_short = {}

    def encode(self, long_url):
        # A new number for every call, so no two calls can share a name.
        number = len(self.long_by_short) + 1
        short_url = "tiny/" + str(number)
        self.long_by_short[short_url] = long_url
        return short_url

    def decode(self, short_url):
        return self.long_by_short[short_url]
