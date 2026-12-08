class AnyFile:
    """Matches every file."""

    def matches(self, file):
        return True


class ExtensionIs:
    """Matches files whose extension is this one, ignoring case."""

    def __init__(self, extension):
        self.extension = extension

    def matches(self, file):
        return file.extension() == self.extension


class NameContains:
    """Matches files whose own name contains this text, ignoring case."""

    def __init__(self, text):
        self.text = text

    def matches(self, file):
        return self.text in file.name.lower()


class SizeBetween:
    """Matches files whose size is within the range, both ends included."""

    def __init__(self, least, most):
        self.least = least
        self.most = most

    def matches(self, file):
        return self.least <= file.size <= self.most


class AndCriterion:
    """Matches when both criteria match."""

    def __init__(self, first, second):
        self.first = first
        self.second = second

    def matches(self, file):
        return self.first.matches(file) and self.second.matches(file)


class OrCriterion:
    """Matches when either criterion matches."""

    def __init__(self, first, second):
        self.first = first
        self.second = second

    def matches(self, file):
        return self.first.matches(file) or self.second.matches(file)


class NotCriterion:
    """Matches when the criterion inside does not."""

    def __init__(self, inner):
        self.inner = inner

    def matches(self, file):
        return not self.inner.matches(file)


class CriteriaBook:
    """Keeps every defined criterion under its name."""

    def __init__(self):
        self.by_name = {}

    def define_extension(self, name, ext):
        ext = ext.lower()
        if not ext:
            return False
        return self._store(name, ExtensionIs(ext))

    def define_name(self, name, text):
        text = text.lower()
        if not text:
            return False
        return self._store(name, NameContains(text))

    def define_size(self, name, min_bytes, max_bytes):
        if min_bytes < 0 or max_bytes < min_bytes:
            return False
        return self._store(name, SizeBetween(min_bytes, max_bytes))

    def define_and(self, name, first, second):
        a, b = self.get(first), self.get(second)
        if a is None or b is None:
            return False
        return self._store(name, AndCriterion(a, b))

    def define_or(self, name, first, second):
        a, b = self.get(first), self.get(second)
        if a is None or b is None:
            return False
        return self._store(name, OrCriterion(a, b))

    def define_not(self, name, other):
        inner = self.get(other)
        if inner is None:
            return False
        return self._store(name, NotCriterion(inner))

    def get(self, name):
        return self.by_name.get(name)

    def _store(self, name, criterion):
        if not name or name in self.by_name:
            return False
        self.by_name[name] = criterion
        return True
