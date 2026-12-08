from book import RuleBook
from evaluator import Evaluator
from items import Item, ItemStore


class RulesEngine:
    '''The class the tests call. It only passes calls along.'''

    def __init__(self):
        self.book = RuleBook()
        self.items = ItemStore()
        self.evaluator = Evaluator(self.book, self.items)

    def add_rule(self, rule_id, kind, params):
        return self.book.add(rule_id, kind, params)

    def add_record(self, record_id, owner, category, cents, month):
        return self.items.add(Item(record_id, owner, category, cents, month, False))

    def verdict(self, record_id, rule_id):
        return self.evaluator.verdict(record_id, rule_id)

    def triggered(self, record_id):
        return self.evaluator.triggered(record_id)

    def flagged(self, rule_id):
        return self.evaluator.flagged(rule_id)

    def total(self, owner, month):
        return self.items.total(owner, month)

    def add_raw_record(self, record_id, owner, category, amount, month):
        cents = Item.parse_cents(amount)
        return self.items.add(Item(record_id, owner, category, 0 if cents is None else cents, month, cents is None))

    def failed(self, rule_id):
        return self.evaluator.failed(rule_id)

    def disable_rule(self, rule_id):
        return self.book.set_on(rule_id, False)

    def enable_rule(self, rule_id):
        return self.book.set_on(rule_id, True)
