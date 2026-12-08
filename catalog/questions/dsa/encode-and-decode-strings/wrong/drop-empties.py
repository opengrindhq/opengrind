class Codec:
    def encode(self, strs):
        return "#".join(strs)

    def decode(self, s):
        return [part for part in s.split("#") if part]
