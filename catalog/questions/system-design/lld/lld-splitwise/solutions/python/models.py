from dataclasses import dataclass


@dataclass
class Expense:
    id: int
    payer: str
    amount: int
    shares: dict  # person -> cents, finished and adding up to the amount
    live: bool = True
