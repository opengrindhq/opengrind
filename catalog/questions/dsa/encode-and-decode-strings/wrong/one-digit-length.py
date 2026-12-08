class Codec:
    def encode(self, strs):
        return "".join(f"{len(s)}:{s}" for s in strs)

    def decode(self, s):
        out = []
        i = 0
        while i < len(s):
            n = int(s[i])
            out.append(s[i + 2 : i + 2 + n])
            i = i + 2 + n
        return out
