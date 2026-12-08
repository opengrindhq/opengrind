class Item:
    '''One record to judge. A bad item is one whose amount could not be read.'''

    def __init__(self, id, owner, category, cents, month, bad):
        self.id = id
        self.owner = owner
        self.category = category
        self.cents = cents
        self.month = month
        self.bad = bad

    @staticmethod
    def parse_cents(text):
        '''A whole number is an optional minus and 1 to 18 digits. Returns None for anything else.'''
        digits = text[1:] if text.startswith('-') else text
        if not 1 <= len(digits) <= 18 or any(c not in '0123456789' for c in digits):
            return None
        return int(text)


class ItemStore:
    '''Keeps the records in the order they were added and totals them by owner and month.'''

    def __init__(self):
        self.items = {}

    def add(self, item):
        if not item.id or not item.owner or not item.category or item.month < 1 or item.id in self.items:
            return False
        self.items[item.id] = item
        return True

    def get(self, item_id):
        return self.items.get(item_id)

    def all(self):
        return list(self.items.values())

    def total(self, owner, month):
        return sum(i.cents for i in self.items.values() if not i.bad and i.owner == owner and i.month == month)
