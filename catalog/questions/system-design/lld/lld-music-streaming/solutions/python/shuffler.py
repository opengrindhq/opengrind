class Shuffler:
    """Turns songs and a seed into one fixed order, with no chance in it."""

    def shuffle(self, songs, seed):
        out = list(songs)
        state = seed % 2147483648
        for i in range(len(out) - 1, 0, -1):
            state = (state * 1103515245 + 12345) % 2147483648
            j = state % (i + 1)
            out[i], out[j] = out[j], out[i]
        return out
