from dataclasses import dataclass


class Level:
    """The four levels, lowest first, compared by their place in the list."""

    NAMES = ("debug", "info", "warning", "error")

    @staticmethod
    def rank(name):
        return Level.NAMES.index(name) if name in Level.NAMES else -1


@dataclass(frozen=True)
class LogEvent:
    time: int
    level: str
    logger: str
    message: str
