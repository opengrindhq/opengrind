"""Expires unpaid orders whose hold has run out and puts their stock back on sale. `manage.py release_reservations`
runs it on a timer, and an admin can run it at once through the API."""
import logging

from django.db import transaction

from depot.config import get_clock
from depot.models import OrderStatus
from depot.queries import orders
from depot.services.orders import release_stock

log = logging.getLogger(__name__)


@transaction.atomic
def release_expired() -> int:
    """How many orders expired."""
    now = get_clock().now()
    expired = [o for o in orders.with_status(OrderStatus.RESERVED)
               if o.reserved_until is not None and o.reserved_until <= now]
    for order in expired:
        release_stock(order)
        order.expire()
        order.save(update_fields=["status", "reserved_until"])
    if expired:
        log.info("released the stock of %d unpaid orders", len(expired))
    return len(expired)
