from rules import BlockedCategory, MonthlyTotal, OverLimit


class RuleKinds:
    '''The table of kinds: a name for each way of making a rule from parameters.'''

    def __init__(self):
        self.factories = {
            'over': OverLimit.create,
            'blocked': BlockedCategory.create,
            'monthly-total': MonthlyTotal.create,
        }

    def make(self, kind, params):
        factory = self.factories.get(kind)
        return None if factory is None else factory(params)
