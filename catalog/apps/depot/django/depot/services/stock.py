"""The shelves: what is on them, what is held for orders, and corrections to the counts."""
import logging

from django.db import transaction

from depot.errors import ApiError
from depot.models import OrderLine, Product, Reservation, Stock
from depot.queries import catalog, stock

log = logging.getLogger(__name__)


def locations() -> list:
    return [{"id": l.id, "code": l.code, "description": l.description} for l in catalog.locations()]


def listing(product_id: int | None) -> list:
    return [to_response(s) for s in stock.listing(product_id)]


def available(product_id: int) -> int:
    """How many of a product can still be ordered."""
    return stock.available_for(product_id)


def reserve(line: OrderLine, now):
    """Holds an order line's quantity on the product's shelves, in pick order: as much as each shelf can spare, then
    the next shelf. The caller has checked that there is enough."""
    remaining = line.quantity
    for shelf in stock.shelves(line.product_id):
        if remaining == 0:
            break
        take = min(shelf.available, remaining)
        if take <= 0:
            continue
        shelf.reserve(take)
        shelf.save(update_fields=["reserved"])
        Reservation.objects.create(order_line=line, stock=shelf, quantity=take, created_at=now)
        remaining -= take
    if remaining > 0:
        log.warning("order line %s is %s short on the shelves", line.id, remaining)


def restock(product: Product, quantity: int):
    """Goods coming back in a state to be sold again go onto the product's first shelf."""
    shelves = stock.shelves(product.id)
    if shelves:
        shelf = shelves[0]
    else:
        shelf = Stock.objects.create(product=product, location=catalog.first_location(), on_hand=0)
    shelf.adjust(quantity)
    shelf.save(update_fields=["on_hand"])


@transaction.atomic
def adjust(data: dict) -> dict:
    if data["delta"] == 0:
        raise ApiError.bad_request("delta: must not be 0")
    product = catalog.product(data["productId"])
    if product is None:
        raise ApiError.bad_request(f"productId: no product {data['productId']}")
    location = catalog.location(data["locationId"])
    if location is None:
        raise ApiError.bad_request(f"locationId: no location {data['locationId']}")
    shelf = stock.shelf(product.id, location.id)
    if shelf is None:
        shelf = Stock.objects.create(product=product, location=location, on_hand=0)
    if shelf.on_hand + data["delta"] < shelf.reserved:
        raise ApiError.conflict(f"only {shelf.available} of {product.sku} on {location.code} are not held for orders")
    shelf.adjust(data["delta"])
    shelf.save(update_fields=["on_hand"])
    log.info("stock of %s on %s changed by %s: %s", product.sku, location.code, data["delta"], data["reason"])
    shelf.product, shelf.location = product, location
    return to_response(shelf)


def to_response(s: Stock) -> dict:
    return {"id": s.id, "productId": s.product_id, "sku": s.product.sku, "locationId": s.location_id,
            "locationCode": s.location.code, "onHand": s.on_hand, "reserved": s.reserved, "available": s.available}
