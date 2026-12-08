from rules import Verdict


class Evaluator:
    '''Turns the rule book and the records into verdicts, without knowing which kinds exist.'''

    def __init__(self, book, items):
        self.book = book
        self.items = items

    def verdict(self, record_id, rule_id):
        item = self.items.get(record_id)
        slot = self.book.get(rule_id)
        if item is None or slot is None:
            return ''
        return self._judge(item, slot)

    def triggered(self, record_id):
        item = self.items.get(record_id)
        if item is None:
            return []
        return [s.id for s in self.book.all() if self._judge(item, s) == Verdict.TRIGGERED]

    def flagged(self, rule_id):
        return self._records_with(rule_id, Verdict.TRIGGERED)

    def failed(self, rule_id):
        return self._records_with(rule_id, Verdict.ERROR)

    def _records_with(self, rule_id, wanted):
        slot = self.book.get(rule_id)
        if slot is None:
            return []
        return [i.id for i in self.items.all() if self._judge(i, slot) == wanted]

    def _judge(self, item, slot):
        return slot.rule.check(item, self.items) if slot.on else Verdict.OFF
