from django.db.models import Count, Sum

from depot.models import Order, OrderLine, OrderStatus

NEWEST_FIRST = ("-placed_at", "-id")


def with_customer(order_id: int) -> Order | None:
    return Order.objects.select_related("customer").filter(pk=order_id).first()


def page(status: str | None, offset: int, limit: int) -> tuple[list, int]:
    """One page of every order, or those with one status, newest first, with their customers; and how many there
    are in all."""
    found = Order.objects.all() if status is None else Order.objects.filter(status=status)
    return list(found.select_related("customer").order_by(*NEWEST_FIRST)[offset:offset + limit]), found.count()


def page_for_customer(customer_id: int, offset: int, limit: int) -> tuple[list, int]:
    found = Order.objects.filter(customer_id=customer_id)
    return list(found.select_related("customer").order_by(*NEWEST_FIRST)[offset:offset + limit]), found.count()


def lines_of(order_id: int) -> list:
    """An order's lines with their products, in line order."""
    return list(OrderLine.objects.filter(order_id=order_id).select_related("product").order_by("id"))


def lines_for_orders(order_ids: list) -> list:
    """The lines of many orders at once, each with its product, in line order."""
    return list(OrderLine.objects.filter(order_id__in=order_ids).select_related("product").order_by("id"))


def paid_queue() -> list:
    """Paid orders waiting to be picked, the longest-waiting first."""
    return list(Order.objects.filter(status=OrderStatus.PAID).select_related("customer").order_by("paid_at", "id"))


def with_status(status: str) -> list:
    return list(Order.objects.filter(status=status))


def sales_between(start, end) -> dict:
    """Orders paid in [start, end), whatever happened to them since: `orders` and `revenue_cents`."""
    return Order.objects.filter(paid_at__gte=start, paid_at__lt=end).aggregate(
        orders=Count("id"), revenue_cents=Sum("total_cents"))
