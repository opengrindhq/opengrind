"""Placing an order: price it, check there is enough of everything, and hold the stock until the customer pays or
the hold runs out."""
from django.db import transaction

from depot.config import depot_settings, get_clock
from depot.errors import ApiError
from depot.models import Order, OrderLine
from depot.queries import catalog, users
from depot.services import stock as stock_service
from depot.services.order_mapper import to_response


@transaction.atomic
def checkout(customer_id: int, data: dict) -> dict:
    now = get_clock().now()
    customer = users.by_id(customer_id)
    if customer is None:
        raise ApiError.unauthorized("authentication required")
    to = data["shipTo"]

    priced = []
    for product_id, quantity in _merged(data["lines"]).items():
        product = catalog.product(product_id)
        if product is None or not product.active:
            raise ApiError.bad_request(f"product {product_id} is not for sale")
        available = stock_service.available(product.id)
        if quantity > available:
            raise ApiError.conflict(f"not enough {product.sku} in stock: {available} left")
        priced.append((product, quantity, product.price_cents))

    subtotal = sum(quantity * price for _, quantity, price in priced)
    order = Order(customer=customer, placed_at=now, ship_name=to["name"].strip(), ship_line1=to["line1"].strip(),
                  ship_city=to["city"].strip(), ship_postal_code=to["postalCode"].strip(),
                  reserved_until=now + depot_settings().reservation_hold)
    order.set_totals(subtotal, shipping_for(subtotal))
    order.save()
    order.assign_number()
    order.save(update_fields=["number"])
    lines = [OrderLine.objects.create(order=order, product=product, quantity=quantity, unit_price_cents=price)
             for product, quantity, price in priced]
    for line in lines:
        stock_service.reserve(line, now)
    return to_response(order, lines)


def shipping_for(subtotal_cents: int) -> int:
    """Shipping is free once the goods come to the threshold."""
    settings = depot_settings()
    return 0 if subtotal_cents >= settings.shipping_free_from_cents else settings.shipping_fee_cents


def _merged(lines: list) -> dict:
    """The quantities by product, in the order the products first appear. Two lines of one product add up."""
    wanted = {}
    for line in lines:
        wanted[line["productId"]] = wanted.get(line["productId"], 0) + line["quantity"]
    return wanted
