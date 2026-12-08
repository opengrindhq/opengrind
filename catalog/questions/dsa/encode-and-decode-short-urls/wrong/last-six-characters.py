class Codec:
    # Wrong on purpose: the short string is the URL's last six characters, so URLs with the same ending collide.
    def __init__(self):
        self.table = {}

    def encode(self, long_url):
        code = long_url[-6:]
        self.table[code] = long_url
        return code

    def decode(self, short_url):
        return self.table[short_url]
