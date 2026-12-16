class FeeRule:
    def of(self, hook):
        raise NotImplementedError


class FlatFee(FeeRule):
    def of(self, hook):
        return 2
