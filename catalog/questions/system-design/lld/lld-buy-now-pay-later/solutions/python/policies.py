class MaxDefaults:
    """Blocks an account once it has this many defaults."""

    def __init__(self, max_defaults):
        self.max_defaults = max_defaults

    def blocks(self, account):
        return account.defaults >= self.max_defaults


class FlatFee:
    """Charges the same fee to every order that defaults."""

    def __init__(self, cents):
        self.cents = cents

    def fee_for(self, order):
        return self.cents
