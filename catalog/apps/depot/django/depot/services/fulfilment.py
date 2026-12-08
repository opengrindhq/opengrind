"""The warehouse floor: what to pick, picking it, and sending it off."""
from django.db import transaction

from depot.config import get_clock
from depot.errors import ApiError
from depot.formats import instant
from depot.models import OrderStatus
from depot.queries import orders, stock
from depot.security.current_user import CurrentUser
from depot.services import orders as order_service


def queue() -> list:
    """Paid orders, the longest-waiting first, each with the shelves to pick from."""
    paid = orders.paid_queue()
    if not paid:
        return []
    held = {}
    for reservation in stock.active_reservations([o.id for o in paid]):
        held.setdefault(reservation.order_line.order_id, []).append(reservation)
    return [{
        "orderId": o.id,
        "number": o.number,
        "customerName": o.customer.full_name,
        "paidAt": instant(o.paid_at),
        "picks": [{"lineId": r.order_line_id, "sku": r.order_line.product.sku, "name": r.order_line.product.name,
                   "locationCode": r.stock.location.code, "quantity": r.quantity} for r in held.get(o.id, [])],
    } for o in paid]


@transaction.atomic
def pick(actor: CurrentUser, order_id: int) -> dict:
    """Takes a paid order's goods off their shelves."""
    order = order_service.find(order_id)
    if order.status != OrderStatus.PAID:
        raise ApiError.conflict(f"order {order.number} is {order.status}; only a paid order can be picked")
    for reservation in stock.active_reservations([order.id]):
        reservation.fulfil()
        reservation.stock.save(update_fields=["on_hand", "reserved"])
        reservation.save(update_fields=["status"])
    order.mark_picked(get_clock().now(), actor.user_id)
    order.save()
    return order_service.respond(order)


@transaction.atomic
def ship(order_id: int, carrier: str, tracking_code: str) -> dict:
    order = order_service.find(order_id)
    if order.status != OrderStatus.PICKED:
        raise ApiError.conflict(f"order {order.number} is {order.status}; only a picked order can be shipped")
    order.mark_shipped(get_clock().now(), carrier.strip(), tracking_code.strip())
    order.save()
    return order_service.respond(order)
