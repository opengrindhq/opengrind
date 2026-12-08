from items import Item


class Verdict:
    '''The words a rule can answer with.'''
    TRIGGERED = 'triggered'
    PASSED = 'passed'
    ERROR = 'error'
    OFF = 'off'


class OverLimit:
    '''Triggers when the amount is strictly above its limit.'''

    def __init__(self, limit):
        self.limit = limit

    @staticmethod
    def create(params):
        if len(params) != 1:
            return None
        limit = Item.parse_cents(params[0])
        return None if limit is None else OverLimit(limit)

    def check(self, item, items):
        if item.bad:
            return Verdict.ERROR
        return Verdict.TRIGGERED if item.cents > self.limit else Verdict.PASSED


class BlockedCategory:
    '''Triggers when the category is exactly one of the blocked ones.'''

    def __init__(self, categories):
        self.categories = categories

    @staticmethod
    def create(params):
        if not params or any(p == '' for p in params):
            return None
        return BlockedCategory(list(params))

    def check(self, item, items):
        return Verdict.TRIGGERED if item.category in self.categories else Verdict.PASSED


class MonthlyTotal:
    '''Triggers when an owner's total for the record's month is strictly above its limit.'''

    def __init__(self, limit):
        self.limit = limit

    @staticmethod
    def create(params):
        if len(params) != 1:
            return None
        limit = Item.parse_cents(params[0])
        return None if limit is None or limit < 0 else MonthlyTotal(limit)

    def check(self, item, items):
        if item.bad:
            return Verdict.ERROR
        return Verdict.TRIGGERED if items.total(item.owner, item.month) > self.limit else Verdict.PASSED
