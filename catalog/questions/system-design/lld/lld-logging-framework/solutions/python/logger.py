class Logger:
    """One named logger: its own level if set, its parent, and the destinations attached to it."""

    def __init__(self, name, parent):
        self.name = name
        self.parent = parent
        self.level = None
        self.attached = []

    def effective_level(self):
        logger = self
        while logger.level is None:
            logger = logger.parent
        return logger.level

    def route(self):
        found = []
        logger = self
        while logger is not None:
            for destination in logger.attached:
                if destination not in found:
                    found.append(destination)
            logger = logger.parent
        return found
