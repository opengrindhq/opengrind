from sources import Cursor


class Ratio:
    """How many parts of the mix each of the two sources gets."""

    def __init__(self, first, second):
        self.first = first
        self.second = second

    def first_is_due(self, taken_first, taken_second):
        """True when the first source is due: it is no further ahead of its share than the second."""
        return taken_first * self.second <= taken_second * self.first


class Mixer:
    """Fills a playlist from two sources in the proportion a ratio gives."""

    def mix(self, first, second, ratio, rule, count):
        playlist = []
        used = set()
        a, b = Cursor(first), Cursor(second)
        taken_a = taken_b = 0
        while len(playlist) < count:
            prefer_a = ratio.first_is_due(taken_a, taken_b)
            from_a = prefer_a
            song = (a if prefer_a else b).take(rule, used)
            if song is None:
                song = (b if prefer_a else a).take(rule, used)
                from_a = not prefer_a
            if song is None:
                break
            used.add(song.id)
            playlist.append(song.id)
            if from_a:
                taken_a += 1
            else:
                taken_b += 1
        return playlist
