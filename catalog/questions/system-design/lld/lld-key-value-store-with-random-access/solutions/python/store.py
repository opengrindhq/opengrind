from document import Document
from kinds import FieldKinds
from transaction import Transaction


class Store:
    """Owns every record by key, and finds the field a call is about."""

    def __init__(self):
        self.documents = {}

    def create(self, key):
        if key == "" or key in self.documents:
            return False
        self.documents[key] = Document()
        return True

    def add_field(self, key, name, kind):
        document = self.documents.get(key)
        if document is None or name == "" or document.field(name) is not None:
            return False
        field = FieldKinds.make(kind)
        if field is None:
            return False
        document.put(name, field)
        return True

    def field(self, key, name):
        document = self.documents.get(key)
        return None if document is None else document.field(name)

    def replace(self, key, name, field):
        self.documents[key].put(name, field)

    def apply(self, ops):
        return Transaction(self).run(ops)
