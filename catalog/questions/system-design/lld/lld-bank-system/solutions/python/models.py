from dataclasses import dataclass, field


@dataclass(frozen=True)
class Terms:
    interest_bp: int = 0
    fee_cents: int = 0


@dataclass
class Account:
    id: str
    owner: str
    kind: object  # the rules of this kind of account
    balance: int = 0
    limit: int = 0
    frozen: bool = False
    history: list = field(default_factory=list)

    def can_pay(self, cents):
        return self.balance - cents >= self.kind.lowest(self)
