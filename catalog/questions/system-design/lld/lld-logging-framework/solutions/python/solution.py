from hub import LogHub


class LoggingFramework:
    """The class the tests call. It only passes calls along to the hub."""

    def __init__(self):
        self.hub = LogHub()

    def add_destination(self, name):
        return self.hub.add_destination(name)

    def set_level(self, level):
        return self.hub.set_level("root", level)

    def log(self, level, message, at):
        return self.hub.log("root", level, message, at)

    def lines(self, destination):
        return self.hub.lines(destination)

    def set_logger_level(self, logger, level):
        return self.hub.set_level(logger, level)

    def attach(self, logger, destination):
        return self.hub.attach(logger, destination)

    def log_as(self, logger, level, message, at):
        return self.hub.log(logger, level, message, at)

    def set_format(self, destination, pattern):
        return self.hub.set_format(destination, pattern)

    def set_threshold(self, destination, level):
        return self.hub.set_threshold(destination, level)

    def set_buffer(self, destination, size):
        return self.hub.set_buffer(destination, size)

    def flush(self, destination):
        return self.hub.flush(destination)
