"""Customers sending goods back, and the warehouse receiving them: what can be sold again goes back on a shelf, and
the customer gets back what they paid for what they returned."""
from datetime import timedelta

from django.db import transaction

from depot.config import depot_settings, get_clock
from depot.errors import ApiError
from depot.formats import day, instant, offset_of, page_response
from depot.models import OrderStatus, Refund, ReturnLine, ReturnRequest, ReturnStatus
from depot.queries import orders, returns
from depot.security.current_user import CurrentUser
from depot.services import orders as order_service
from depot.services import stock as stock_service


@transaction.atomic
def request(actor: CurrentUser, data: dict) -> dict:
    """A customer asks to send back some units of a shipped order, within the return window. A unit already on its
    way back or refunded can't be returned again."""
    order = order_service.find(data["orderId"])
    if not actor.owns(order):
        raise ApiError.forbidden("not your order")
    if order.status != OrderStatus.SHIPPED:
        raise ApiError.conflict(f"order {order.number} is {order.status}; only a shipped order can be returned")
    now = get_clock().now()
    window_ends = order.shipped_at + timedelta(days=depot_settings().return_window_days)
    if now > window_ends:
        raise ApiError.conflict(f"the return window for order {order.number} closed on {day(window_ends.date())}")
    on_order = {line.id: line for line in orders.lines_of(order.id)}
    wanted = {}
    for index, line in enumerate(data["lines"]):
        if line["lineId"] not in on_order:
            raise ApiError.bad_request(
                f"lines[{index}].lineId: line {line['lineId']} is not on order {order.number}")
        wanted[line["lineId"]] = wanted.get(line["lineId"], 0) + line["quantity"]
    for line_id, quantity in wanted.items():
        line = on_order[line_id]
        left = line.quantity - returns.already_returned(line.id)
        if quantity > left:
            raise ApiError.conflict(
                f"only {left} of {line.product.sku} on order {order.number} can still be returned")
    created = ReturnRequest.objects.create(order=order, reason=data["reason"].strip(), requested_at=now)
    for line_id, quantity in wanted.items():
        ReturnLine.objects.create(return_request=created, order_line=on_order[line_id], quantity=quantity)
    return to_response(created)


def list_returns(status: str | None, page: int, size: int) -> dict:
    """Returns for the managers, newest first, optionally only those with one status."""
    found, total = returns.page(status, offset_of(page, size), size)
    return page_response(page, size, total, [{
        "id": r.id, "orderId": r.order_id, "orderNumber": r.order.number, "status": r.status, "reason": r.reason,
        "requestedAt": instant(r.requested_at), "refundCents": r.refund_cents,
    } for r in found])


def get(actor: CurrentUser, return_id: int) -> dict:
    found = _find(return_id)
    if not actor.is_manager and not actor.owns(found.order):
        raise ApiError.forbidden("not your return")
    return to_response(found)


@transaction.atomic
def receive(return_id: int, inspections: list) -> dict:
    """The parcel has arrived. Each line is restocked unless it was found unfit to sell, and the customer is refunded
    for every unit, fit or not. Shipping is refunded too once every unit of the order has come back."""
    found = _find(return_id)
    _require_requested(found)
    lines = returns.lines_of(found.id)
    on_return = {line.order_line_id for line in lines}
    resellable = {}
    for index, inspection in enumerate(inspections):
        if inspection["lineId"] not in on_return:
            raise ApiError.bad_request(
                f"lines[{index}].lineId: line {inspection['lineId']} is not on return {found.id}")
        resellable[inspection["lineId"]] = inspection["resellable"]

    refund = 0
    for line in lines:
        ordered = line.order_line
        fit = resellable.get(ordered.id, True)
        line.resellable = fit
        line.save(update_fields=["resellable"])
        if fit:
            stock_service.restock(ordered.product, line.quantity)
        refund += line.quantity * ordered.unit_price_cents
    order = found.order
    if _every_unit_back(order, found):
        refund += order.shipping_cents
    now = get_clock().now()
    Refund.objects.create(order=order, return_request=found, amount_cents=refund, created_at=now)
    found.refunded(now, refund)
    found.save()
    return to_response(found, lines)


@transaction.atomic
def reject(return_id: int, note: str) -> dict:
    """A manager turns a return down; its units may then be returned again."""
    found = _find(return_id)
    _require_requested(found)
    found.reject(get_clock().now(), note.strip())
    found.save()
    return to_response(found)


def _every_unit_back(order, receiving: ReturnRequest) -> bool:
    """Whether, with this return, every unit of the order has been refunded."""
    back = {}
    for line in returns.lines_for_order(order.id):
        if line.return_request.status == ReturnStatus.REFUNDED or line.return_request_id == receiving.id:
            back[line.order_line_id] = back.get(line.order_line_id, 0) + line.quantity
    return all(back.get(line.id, 0) >= line.quantity for line in orders.lines_of(order.id))


def _find(return_id: int) -> ReturnRequest:
    found = returns.by_id(return_id)
    if found is None:
        raise ApiError.not_found("return", return_id)
    return found


def _require_requested(found: ReturnRequest):
    if found.status != ReturnStatus.REQUESTED:
        raise ApiError.conflict(f"return {found.id} is already {found.status}")


def to_response(r: ReturnRequest, lines: list | None = None) -> dict:
    lines = returns.lines_of(r.id) if lines is None else lines
    return {
        "id": r.id, "orderId": r.order_id, "orderNumber": r.order.number, "status": r.status, "reason": r.reason,
        "requestedAt": instant(r.requested_at), "closedAt": instant(r.closed_at), "note": r.note,
        "refundCents": r.refund_cents,
        "lines": [{"lineId": line.order_line_id, "sku": line.order_line.product.sku, "quantity": line.quantity,
                   "unitPriceCents": line.order_line.unit_price_cents, "resellable": line.resellable}
                  for line in lines],
    }
