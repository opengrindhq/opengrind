from states import Idle


class Session:
    """Holds the account of the card in the machine and the state the session is in."""

    def __init__(self):
        self.state = Idle()
        self.account = None

    def insert_card(self, card):
        return self.state.insert_card(self, card)

    def enter_pin(self, pin):
        return self.state.enter_pin(self, pin)

    def eject(self):
        return self.state.eject(self)

    def state_name(self):
        return self.state.name()

    def run(self, transaction, cash, refused):
        return transaction.execute(self.account, cash) if self.state.ready() else refused

    def move_to(self, next_state, account):
        self.state = next_state
        self.account = account
