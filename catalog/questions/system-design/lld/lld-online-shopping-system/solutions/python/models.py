from dataclasses import dataclass, field


@dataclass
class Product:
    sku: str
    price: int
    stock: int


@dataclass
class Cart:
    shopper: str
    lines: dict = field(default_factory=dict)
    held: bool = False
    held_until: int = 0

    def quantity(self, sku):
        return self.lines.get(sku, 0)


@dataclass
class Order:
    id: str
    lines: dict
    total: int
    status: str = "paid"
