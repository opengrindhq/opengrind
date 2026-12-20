class Codec:
    def encode(self, strs):
        s = ",".join(strs)
        return s

    def decode(self, s):
        pieces = s.split(",")
        return pieces
