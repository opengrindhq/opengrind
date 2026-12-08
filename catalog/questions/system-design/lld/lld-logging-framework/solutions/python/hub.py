from destination import Destination
from logger import Logger
from models import Level, LogEvent
from sinks import MemorySink


class LogHub:
    """Owns every logger and destination, and turns one call into lines in the right places."""

    def __init__(self):
        self.root = Logger("root", None)
        self.root.level = Level.rank("info")
        self.loggers = {"root": self.root}
        self.destinations = {}
        self.sinks = {}

    def logger(self, name):
        if name in self.loggers:
            return self.loggers[name]
        if not name or name.startswith(".") or name.endswith(".") or ".." in name:
            return None
        dot = name.rfind(".")
        parent = self.root if dot < 0 else self.logger(name[:dot])
        self.loggers[name] = Logger(name, parent)
        return self.loggers[name]

    def _create(self, name):
        sink = MemorySink()
        self.sinks[name] = sink
        self.destinations[name] = Destination(name, sink)
        return self.destinations[name]

    def add_destination(self, name):
        if not name or name in self.destinations:
            return False
        self.root.attached.append(self._create(name))
        return True

    def set_level(self, logger_name, level):
        rank = Level.rank(level)
        logger = self.logger(logger_name)
        if rank < 0 or logger is None:
            return False
        logger.level = rank
        return True

    def attach(self, logger_name, destination_name):
        logger = self.logger(logger_name)
        if logger is None or not destination_name:
            return False
        destination = self.destinations.get(destination_name) or self._create(destination_name)
        if destination in logger.attached:
            return False
        logger.attached.append(destination)
        return True

    def log(self, logger_name, level, message, at):
        rank = Level.rank(level)
        logger = self.logger(logger_name)
        if rank < 0 or logger is None or rank < logger.effective_level():
            return 0
        event = LogEvent(at, level, logger.name, message)
        return sum(1 for destination in logger.route() if destination.accept(event))

    def lines(self, name):
        sink = self.sinks.get(name)
        return [] if sink is None else list(sink.lines)

    def set_format(self, name, pattern):
        destination = self.destinations.get(name)
        if destination is None:
            return False
        destination.set_format(pattern)
        return True

    def set_threshold(self, name, level):
        destination = self.destinations.get(name)
        rank = Level.rank(level)
        if destination is None or rank < 0:
            return False
        destination.set_threshold(rank)
        return True

    def set_buffer(self, name, size):
        destination = self.destinations.get(name)
        if destination is None or size < 0:
            return False
        destination.set_buffer(size)
        return True

    def flush(self, name):
        destination = self.destinations.get(name)
        return 0 if destination is None else destination.flush()
