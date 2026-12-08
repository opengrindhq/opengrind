from dataclasses import dataclass, field


@dataclass
class Wallet:
    """One wallet: its balance, its linked cards, and a version that rises on every change."""
    id: str
    owner: str
    cards: set = field(default_factory=set)
    balance: int = 0
    version: int = 0

    def change(self, delta):
        self.balance += delta
        self.version += 1


class Wallets:
    """Owns every wallet, in the order they were opened."""

    def __init__(self):
        self.by_id = {}

    def create(self, owner):
        if not owner:
            return ""
        wallet_id = f"W-{len(self.by_id) + 1}"
        self.by_id[wallet_id] = Wallet(wallet_id, owner)
        return wallet_id

    def find(self, wallet_id):
        return self.by_id.get(wallet_id)

    def link_card(self, wallet_id, card):
        wallet = self.by_id.get(wallet_id)
        if wallet is None or not card or card in wallet.cards:
            return False
        wallet.cards.add(card)
        return True

    def all(self):
        return list(self.by_id.values())
