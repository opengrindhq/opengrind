import re

FORMAT = re.compile(r"([0-9]{1,10}) ([0-9]{1,10}) ([0-9]{1,10}):([LRCDH]*)")


class Recording:
    """A saved game: the board's size, the seed and the inputs. Never the board itself, which the inputs rebuild."""

    def __init__(self, width, height, seed, inputs):
        self.width = width
        self.height = height
        self.seed = seed
        self.inputs = inputs

    @staticmethod
    def parse(text):
        """The recording in text such as 6 8 42:LLH, or None when it is malformed or out of range."""
        m = FORMAT.fullmatch(text)
        if m is None:
            return None
        width, height, seed = int(m.group(1)), int(m.group(2)), int(m.group(3))
        if not (4 <= width <= 12 and 4 <= height <= 24 and seed <= 2147483647):
            return None
        return Recording(width, height, seed, m.group(4))

    def text(self):
        return f"{self.width} {self.height} {self.seed}:{self.inputs}"

    def replay(self):
        from game import Game
        game = Game(self.width, self.height, self.seed)
        for letter in self.inputs:
            game.press(letter)
        return game
