from kinds import RuleKinds


class RuleSlot:
    '''One configured rule, with its id and whether it is switched on.'''

    def __init__(self, id, rule):
        self.id = id
        self.rule = rule
        self.on = True


class RuleBook:
    '''Keeps the rules in the order they were added.'''

    def __init__(self):
        self.slots = {}
        self.kinds = RuleKinds()

    def add(self, rule_id, kind, params):
        if not rule_id or rule_id in self.slots:
            return False
        rule = self.kinds.make(kind, params)
        if rule is None:
            return False
        self.slots[rule_id] = RuleSlot(rule_id, rule)
        return True

    def get(self, rule_id):
        return self.slots.get(rule_id)

    def all(self):
        return list(self.slots.values())

    def set_on(self, rule_id, on):
        slot = self.slots.get(rule_id)
        if slot is None or slot.on == on:
            return False
        slot.on = on
        return True
