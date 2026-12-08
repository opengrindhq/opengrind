class OpenToAll:
    """The sale of a show nobody has set a sale for: anyone, any time."""

    def allows(self, fan, at):
        return True

    def add_fan(self, fan):
        return False


class GeneralSale:
    """Anyone may hold, from opens up to but not including closes."""

    def __init__(self, opens, closes):
        self.opens = opens
        self.closes = closes

    def allows(self, fan, at):
        return self.opens <= at < self.closes

    def add_fan(self, fan):
        return False


class PresaleSale:
    """Only fans on the list may hold, inside the window."""

    def __init__(self, opens, closes):
        self.opens = opens
        self.closes = closes
        self.fans = set()

    def allows(self, fan, at):
        return self.opens <= at < self.closes and fan in self.fans

    def add_fan(self, fan):
        if fan in self.fans:
            return False
        self.fans.add(fan)
        return True
