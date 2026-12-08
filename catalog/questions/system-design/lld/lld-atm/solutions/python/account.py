from dataclasses import dataclass

TRIES = 3  # wrong PINs in a row before the card is kept


@dataclass(eq=False)
class Account:
    """The bank's record for one card: its PIN, its wrong tries and its balance."""

    card: str
    pin: str
    balance: int
    wrong_tries: int = 0
    kept: bool = False

    def check_pin(self, guess):
        if guess == self.pin:
            self.wrong_tries = 0
            return True
        self.wrong_tries += 1
        if self.wrong_tries >= TRIES:
            self.kept = True
        return False

    def can_pay(self, amount):
        return 0 < amount <= self.balance

    def debit(self, amount):
        self.balance -= amount

    def credit(self, amount):
        self.balance += amount
