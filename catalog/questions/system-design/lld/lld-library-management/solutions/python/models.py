class Item:
    """One title the library owns, with its copies and the members waiting for it."""

    def __init__(self, id, title, terms):
        self.id = id
        self.title = title
        self.terms = terms
        self.copies = []
        self.queue = []


class Copy:
    """One physical copy: on the shelf, on loan to a member, or held for a member."""

    def __init__(self, id, item):
        self.id = id
        self.item = item
        self.borrower = None
        self.held_for = None
        self.due = 0


class Member:
    """A person who borrows, with the copies they hold and the fines they owe."""

    def __init__(self, id, name):
        self.id = id
        self.name = name
        self.loans = []
        self.owed = 0
