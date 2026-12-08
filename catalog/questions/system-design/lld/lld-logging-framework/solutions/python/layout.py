TOKENS = ("{time}", "{level}", "{logger}", "{message}")


class PatternLayout:
    """Turns an event into a line by reading its pattern once, left to right."""

    DEFAULT = "{time} {level} {logger}: {message}"

    def __init__(self, pattern):
        self.pattern = pattern

    def format(self, event):
        out = []
        i = 0
        while i < len(self.pattern):
            token = self._token_at(i)
            if token is not None:
                out.append(self._value(token, event))
                i += len(token)
            else:
                out.append(self.pattern[i])
                i += 1
        return "".join(out)

    def _token_at(self, i):
        return next((token for token in TOKENS if self.pattern.startswith(token, i)), None)

    @staticmethod
    def _value(token, event):
        if token == "{time}":
            return str(event.time)
        if token == "{level}":
            return event.level.upper()
        if token == "{logger}":
            return event.logger
        return event.message
