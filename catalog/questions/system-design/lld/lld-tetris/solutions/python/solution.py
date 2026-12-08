from game import Game
from recording import Recording


class Tetris:
    """The class the tests call. It only passes calls along to the game."""

    def __init__(self, width, height, seed):
        self.game = Game(width, height, seed)

    def left(self):
        return self.game.left()

    def right(self):
        return self.game.right()

    def rotate(self):
        return self.game.rotate()

    def down(self):
        return self.game.down()

    def drop(self):
        return self.game.drop()

    def row(self, r):
        return self.game.row(r)

    def current(self):
        return self.game.current()

    def next_piece(self):
        return self.game.next_piece()

    def lines(self):
        return self.game.lines()

    def status(self):
        return self.game.status()

    def pause(self):
        return self.game.pause()

    def resume(self):
        return self.game.resume()

    def save(self):
        return self.game.recording().text()

    def load(self, text):
        recording = Recording.parse(text)
        if recording is None:
            return False
        self.game = recording.replay()
        return True
