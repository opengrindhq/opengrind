class Codec:
    def encode(self, strs):
        s = ""
        for word in strs:
            header = f"{len(word)}:"  # the length, and a colon where its digits end
            start = len(s)  # where this header goes
            s += header + word
        return s

    def decode(self, s):
        out = []
        i = 0
        while i < len(s):
            j = s.index(":", i)  # the first colon from i ends the length
            digits = s[i:j]
            n = int(digits)
            word = s[j + 1 : j + 1 + n]  # n characters, taken whole: never searched
            out.append(word)
            i = j + 1 + n
        return out
