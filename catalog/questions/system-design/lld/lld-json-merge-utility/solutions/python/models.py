class Scalar:
    """A value that is not a container: null, true, false, an integer or a text, kept as its JSON text."""

    def __init__(self, text):
        self.text = text

    @staticmethod
    def parse(literal):
        """The scalar for a JSON literal, or None if the text is not one."""
        ok = literal in ('null', 'true', 'false') or Scalar._is_integer(literal) or Scalar._is_text(literal)
        return Scalar(literal) if ok else None

    @staticmethod
    def _is_integer(s):
        start = 1 if s.startswith('-') else 0
        if start >= len(s):
            return False
        if s[start] == '0':
            return len(s) == 1
        return all('0' <= c <= '9' for c in s[start:])

    @staticmethod
    def _is_text(s):
        inner = s[1:-1]
        return len(s) >= 2 and s[0] == '"' and s[-1] == '"' and '"' not in inner and chr(92) not in inner

    def copy(self):
        return self

    def render(self):
        return self.text


class Arr:
    """A JSON array."""

    def __init__(self):
        self.items = []

    def copy(self):
        made = Arr()
        made.items = [item.copy() for item in self.items]
        return made

    def render(self):
        return '[' + ','.join(item.render() for item in self.items) + ']'


class Obj:
    """A JSON object; keys keep the order they were added in."""

    def __init__(self):
        self.fields = {}

    def copy(self):
        made = Obj()
        made.fields = {key: value.copy() for key, value in self.fields.items()}
        return made

    def render(self):
        return '{' + ','.join(f'"{key}":{value.render()}' for key, value in self.fields.items()) + '}'

    def walk(self, keys):
        """The object at the end of these keys, made if missing, or None if a key leads into something that is not an object."""
        at = self
        for key in keys:
            nxt = at.fields.get(key)
            if nxt is None:
                nxt = Obj()
                at.fields[key] = nxt
            elif not isinstance(nxt, Obj):
                return None
            at = nxt
        return at
