class Linear:
    """Moves on to the next entry, and stops after the last one."""

    def next(self, position, size, ended):
        return position + 1 if position + 1 < size else -1


class RepeatOne:
    """Plays the current song again when it ends, and otherwise leaves the choice to another rule."""

    def __init__(self, otherwise):
        self.otherwise = otherwise

    def next(self, position, size, ended):
        if ended and position >= 0:
            return position
        return self.otherwise.next(position, size, ended)


class RepeatAll:
    """Moves on to the next entry, and goes back to the first after the last one."""

    def next(self, position, size, ended):
        if size == 0:
            return -1
        return position + 1 if position + 1 < size else 0
