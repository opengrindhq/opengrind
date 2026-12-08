class Document:
    """One key's record: its fields by name."""

    def __init__(self):
        self.fields = {}

    def field(self, name):
        return self.fields.get(name)

    def put(self, name, field):
        self.fields[name] = field
