from bank import Bank
from cash_box import CashBox
from session import Session
from transactions import BalanceInquiry, Deposit, Transfer, Withdrawal


class ATM:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.bank = Bank()
        self.cash_box = CashBox()
        self.session = Session()

    def add_card(self, card, pin, balance):
        return self.bank.add_card(card, pin, balance)

    def insert_card(self, card):
        return self.session.insert_card(self.bank.find(card))

    def enter_pin(self, pin):
        return self.session.enter_pin(pin)

    def balance(self):
        return self.session.run(BalanceInquiry(), self.cash_box, -1)

    def eject(self):
        return self.session.eject()

    def state(self):
        return self.session.state_name()

    def load_notes(self, note, count):
        return self.cash_box.load(note, count)

    def machine_cash(self):
        return self.cash_box.total()

    def withdraw(self, amount):
        return self.session.run(Withdrawal(amount), self.cash_box, [])

    def deposit(self, note, count):
        return self.session.run(Deposit(note, count), self.cash_box, False)

    def transfer(self, to_card, amount):
        return self.session.run(Transfer(self.bank.find(to_card), amount), self.cash_box, False)
