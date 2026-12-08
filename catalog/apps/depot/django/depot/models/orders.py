from django.db import models

from depot.models.catalog import Product, Stock
from depot.models.user import User


class OrderStatus(models.TextChoices):
    """RESERVED: placed, stock held, waiting for payment until the hold runs out. PAID: waiting to be picked. PICKED:
    on the packing bench. SHIPPED: gone. CANCELLED by the customer or the warehouse before picking; EXPIRED when the
    hold ran out unpaid."""

    RESERVED = "RESERVED"
    PAID = "PAID"
    PICKED = "PICKED"
    SHIPPED = "SHIPPED"
    CANCELLED = "CANCELLED"
    EXPIRED = "EXPIRED"


class Order(models.Model):
    """A customer's order. Amounts are in cents and are fixed when the order is placed. The ship-to address is copied
    onto the order, so a customer's later moves don't change where it went."""

    number = models.CharField(max_length=16, unique=True, null=True)
    customer = models.ForeignKey(User, on_delete=models.PROTECT, related_name="orders")
    status = models.CharField(max_length=16, choices=OrderStatus.choices, default=OrderStatus.RESERVED)
    placed_at = models.DateTimeField()
    # Until when the stock is held for an unpaid order; null once it is paid.
    reserved_until = models.DateTimeField(null=True)
    paid_at = models.DateTimeField(null=True)
    payment_reference = models.CharField(max_length=64, null=True)
    cancelled_at = models.DateTimeField(null=True)
    picked_at = models.DateTimeField(null=True)
    picked_by = models.ForeignKey(User, on_delete=models.PROTECT, null=True, related_name="+")
    shipped_at = models.DateTimeField(null=True)
    carrier = models.CharField(max_length=40, null=True)
    tracking_code = models.CharField(max_length=64, null=True)
    ship_name = models.CharField(max_length=100)
    ship_line1 = models.CharField(max_length=120)
    ship_city = models.CharField(max_length=80)
    ship_postal_code = models.CharField(max_length=16)
    subtotal_cents = models.IntegerField(default=0)
    shipping_cents = models.IntegerField(default=0)
    total_cents = models.IntegerField(default=0)

    class Meta:
        db_table = "orders"
        indexes = [models.Index(fields=["customer", "placed_at"], name="idx_order_customer"),
                   models.Index(fields=["status", "placed_at"], name="idx_order_status")]

    def set_totals(self, subtotal_cents: int, shipping_cents: int):
        self.subtotal_cents = subtotal_cents
        self.shipping_cents = shipping_cents
        self.total_cents = subtotal_cents + shipping_cents

    def assign_number(self):
        self.number = f"D-{1000 + self.id}"

    def mark_paid(self, at, reference: str):
        self.status = OrderStatus.PAID
        self.paid_at = at
        self.payment_reference = reference
        self.reserved_until = None

    def cancel(self, at):
        self.status = OrderStatus.CANCELLED
        self.cancelled_at = at
        self.reserved_until = None

    def expire(self):
        self.status = OrderStatus.EXPIRED
        self.reserved_until = None

    def mark_picked(self, at, picker_id: int):
        self.status = OrderStatus.PICKED
        self.picked_at = at
        self.picked_by_id = picker_id

    def mark_shipped(self, at, carrier: str, tracking_code: str):
        self.status = OrderStatus.SHIPPED
        self.shipped_at = at
        self.carrier = carrier
        self.tracking_code = tracking_code


class OrderLine(models.Model):
    """One product on an order, at the price it was sold for."""

    order = models.ForeignKey(Order, on_delete=models.CASCADE, related_name="lines")
    product = models.ForeignKey(Product, on_delete=models.PROTECT, related_name="+")
    quantity = models.IntegerField()
    unit_price_cents = models.IntegerField()

    class Meta:
        db_table = "order_lines"
        ordering = ["id"]

    @property
    def line_total_cents(self) -> int:
        return self.quantity * self.unit_price_cents


class ReservationStatus(models.TextChoices):
    ACTIVE = "ACTIVE"
    FULFILLED = "FULFILLED"
    RELEASED = "RELEASED"


class Reservation(models.Model):
    """Part of an order line held on one shelf. A line that one shelf can't cover has a reservation on each shelf it
    takes from. While it is ACTIVE its quantity is counted in the shelf's `reserved`; picking makes it FULFILLED, and
    a cancelled or expired order RELEASED."""

    order_line = models.ForeignKey(OrderLine, on_delete=models.CASCADE, related_name="reservations")
    stock = models.ForeignKey(Stock, on_delete=models.PROTECT, related_name="reservations")
    quantity = models.IntegerField()
    status = models.CharField(max_length=16, choices=ReservationStatus.choices, default=ReservationStatus.ACTIVE)
    created_at = models.DateTimeField()

    class Meta:
        db_table = "reservations"

    def release(self):
        """Frees the held units. The caller saves the reservation and its shelf."""
        if self.status == ReservationStatus.ACTIVE:
            self.stock.release(self.quantity)
            self.status = ReservationStatus.RELEASED

    def fulfil(self):
        """Takes the held units off the shelf. The caller saves the reservation and its shelf."""
        if self.status == ReservationStatus.ACTIVE:
            self.stock.pick(self.quantity)
            self.status = ReservationStatus.FULFILLED


class ReturnStatus(models.TextChoices):
    REQUESTED = "REQUESTED"
    REFUNDED = "REFUNDED"
    REJECTED = "REJECTED"


class ReturnRequest(models.Model):
    """A customer sending goods back. REQUESTED until the parcel reaches the warehouse; a manager then receives it,
    which restocks what can be sold again and refunds it (REFUNDED), or rejects it (REJECTED)."""

    order = models.ForeignKey(Order, on_delete=models.PROTECT, related_name="returns")
    status = models.CharField(max_length=16, choices=ReturnStatus.choices, default=ReturnStatus.REQUESTED)
    reason = models.CharField(max_length=200)
    requested_at = models.DateTimeField()
    closed_at = models.DateTimeField(null=True)
    note = models.CharField(max_length=200, null=True)
    refund_cents = models.IntegerField(null=True)

    class Meta:
        db_table = "returns"

    def refunded(self, at, amount_cents: int):
        self.status = ReturnStatus.REFUNDED
        self.closed_at = at
        self.refund_cents = amount_cents

    def reject(self, at, note: str):
        self.status = ReturnStatus.REJECTED
        self.closed_at = at
        self.note = note


class ReturnLine(models.Model):
    """Some units of one order line coming back. `resellable` is set when the parcel is received."""

    return_request = models.ForeignKey(ReturnRequest, on_delete=models.CASCADE, related_name="lines")
    order_line = models.ForeignKey(OrderLine, on_delete=models.PROTECT, related_name="return_lines")
    quantity = models.IntegerField()
    resellable = models.BooleanField(null=True)

    class Meta:
        db_table = "return_lines"


class Refund(models.Model):
    """Money paid back: for a received return, or in full for a paid order that was cancelled."""

    order = models.ForeignKey(Order, on_delete=models.PROTECT, related_name="refunds")
    return_request = models.ForeignKey(ReturnRequest, on_delete=models.PROTECT, null=True, related_name="refunds")
    amount_cents = models.IntegerField()
    created_at = models.DateTimeField()

    class Meta:
        db_table = "refunds"
