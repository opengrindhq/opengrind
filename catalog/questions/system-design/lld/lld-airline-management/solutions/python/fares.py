class Flex:
    """Refundable: gives back everything that was paid."""

    def refund(self, paid):
        return paid


class Saver:
    """Mostly non-refundable: gives back a quarter, rounded down."""

    def refund(self, paid):
        return paid * 25 // 100
