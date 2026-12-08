from django.db import models


class Category(models.Model):
    name = models.CharField(max_length=60, unique=True)

    class Meta:
        db_table = "categories"


class Product(models.Model):
    """Something the shop sells. The price is in cents and is what a new order pays; an order line keeps the price it
    was sold at. A product that is no longer sold is made inactive, never deleted, because old orders point at it."""

    sku = models.CharField(max_length=32, unique=True)
    name = models.CharField(max_length=120)
    category = models.ForeignKey(Category, on_delete=models.PROTECT, related_name="products")
    price_cents = models.IntegerField()
    active = models.BooleanField(default=True)

    class Meta:
        db_table = "products"


class Location(models.Model):
    """A shelf in the warehouse, such as `A-01`. Pickers walk the shelves in code order, so stock is reserved and
    picked in that order too."""

    code = models.CharField(max_length=16, unique=True)
    description = models.CharField(max_length=80)

    class Meta:
        db_table = "locations"


class Stock(models.Model):
    """How many of one product sit on one shelf. `on_hand` is what is physically there; `reserved` is the part of it
    held for orders that haven't been picked yet. What can still be sold is the difference."""

    product = models.ForeignKey(Product, on_delete=models.PROTECT, related_name="shelves")
    location = models.ForeignKey(Location, on_delete=models.PROTECT, related_name="shelves")
    on_hand = models.IntegerField(default=0)
    reserved = models.IntegerField(default=0)

    class Meta:
        db_table = "stock"
        constraints = [models.UniqueConstraint(fields=["product", "location"], name="stock_product_location")]

    @property
    def available(self) -> int:
        return self.on_hand - self.reserved

    def reserve(self, quantity: int):
        self.reserved += quantity

    def release(self, quantity: int):
        self.reserved = max(0, self.reserved - quantity)

    def pick(self, quantity: int):
        """The goods leave the shelf: they were reserved, and now they are gone."""
        self.on_hand -= quantity
        self.reserved -= quantity

    def adjust(self, delta: int):
        self.on_hand += delta
