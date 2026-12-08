from django.db.models import Sum
from django.db.models.functions import Coalesce

from depot.models import Refund, ReturnLine, ReturnRequest, ReturnStatus


def by_id(return_id: int) -> ReturnRequest | None:
    return ReturnRequest.objects.select_related("order").filter(pk=return_id).first()


def lines_of(return_id: int) -> list:
    """A return's lines with their order lines and products, in line order."""
    return list(ReturnLine.objects.filter(return_request_id=return_id)
                .select_related("order_line__product").order_by("id"))


def page(status: str | None, offset: int, limit: int) -> tuple[list, int]:
    """One page of every return, or those with one status, newest first, with their orders; and how many there are
    in all."""
    found = ReturnRequest.objects.all() if status is None else ReturnRequest.objects.filter(status=status)
    newest_first = found.select_related("order").order_by("-requested_at", "-id")
    return list(newest_first[offset:offset + limit]), found.count()


def lines_for_order(order_id: int) -> list:
    """Every line of every return of an order, with its return."""
    return list(ReturnLine.objects.filter(return_request__order_id=order_id).select_related("return_request"))


def already_returned(order_line_id: int) -> int:
    """Units of an order line that its returns already cover."""
    total = ReturnLine.objects.filter(
        order_line_id=order_line_id,
        return_request__status__in=[ReturnStatus.REQUESTED, ReturnStatus.REFUNDED],
    ).aggregate(quantity=Coalesce(Sum("quantity"), 0))
    return total["quantity"]


def refunded_between(start, end) -> int:
    total = Refund.objects.filter(created_at__gte=start, created_at__lt=end).aggregate(
        amount=Coalesce(Sum("amount_cents"), 0))
    return total["amount"]
