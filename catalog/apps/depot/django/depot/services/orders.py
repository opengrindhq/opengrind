"""Reading orders, paying for them and cancelling them."""
from django.db import transaction

from depot.config import get_clock
from depot.errors import ApiError
from depot.formats import instant, offset_of, page_response
from depot.models import Order, OrderStatus, Refund
from depot.queries import orders, stock
from depot.security.current_user import CurrentUser
from depot.services.order_mapper import to_response, to_summary


def list_orders(status: str | None, page: int, size: int) -> dict:
    """Every order, or those with one status, newest first. For the warehouse."""
    found, total = orders.page(status, offset_of(page, size), size)
    return page_response(page, size, total, summaries(found))


def mine(actor: CurrentUser, page: int, size: int) -> dict:
    """The signed-in customer's orders, newest first."""
    customer_id = actor.customer_id()
    found, total = orders.page_for_customer(customer_id, offset_of(page, size), size)
    return page_response(page, size, total, summaries(found))


def get(actor: CurrentUser, order_id: int) -> dict:
    return respond(readable(actor, order_id))


@transaction.atomic
def pay(actor: CurrentUser, order_id: int, payment_reference: str) -> dict:
    """The customer pays while the hold lasts; the stock then stays held until the order is picked."""
    order = find(order_id)
    if not actor.owns(order):
        raise ApiError.forbidden("not your order")
    if order.status != OrderStatus.RESERVED:
        raise ApiError.conflict(f"order {order.number} is {order.status}; only a reserved order can be paid")
    now = get_clock().now()
    if now >= order.reserved_until:
        raise ApiError.conflict(f"the hold on order {order.number} ran out at {instant(order.reserved_until)}")
    order.mark_paid(now, payment_reference.strip())
    order.save()
    return respond(order)


@transaction.atomic
def cancel(actor: CurrentUser, order_id: int) -> dict:
    """The customer or a manager cancels an order that hasn't been picked. Its stock goes back on sale, and a paid
    order is refunded in full."""
    order = find(order_id)
    if not actor.owns(order) and not actor.is_manager:
        raise ApiError.forbidden("not your order")
    if order.status not in (OrderStatus.RESERVED, OrderStatus.PAID):
        raise ApiError.conflict(
            f"order {order.number} is {order.status}; only a reserved or paid order can be cancelled")
    now = get_clock().now()
    release_stock(order)
    if order.status == OrderStatus.PAID:
        Refund.objects.create(order=order, return_request=None, amount_cents=order.total_cents, created_at=now)
    order.cancel(now)
    order.save()
    return respond(order)


def release_stock(order: Order):
    """Frees what the order still holds on the shelves."""
    for reservation in stock.active_reservations([order.id]):
        reservation.release()
        reservation.stock.save(update_fields=["reserved"])
        reservation.save(update_fields=["status"])


def find(order_id: int) -> Order:
    order = orders.with_customer(order_id)
    if order is None:
        raise ApiError.not_found("order", order_id)
    return order


def readable(actor: CurrentUser, order_id: int) -> Order:
    """The order, if the signed-in user may read it: its customer, or anyone on the staff."""
    order = find(order_id)
    if not actor.is_staff and not actor.owns(order):
        raise ApiError.forbidden("not your order")
    return order


def respond(order: Order) -> dict:
    return to_response(order, orders.lines_of(order.id))


def summaries(page: list) -> list:
    """The page's orders as summaries. Their lines are read in one query for the whole page."""
    lines_by_order = {}
    if page:
        for line in orders.lines_for_orders([o.id for o in page]):
            lines_by_order.setdefault(line.order_id, []).append(line)
    return [to_summary(o, lines_by_order.get(o.id, [])) for o in page]
