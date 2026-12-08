"""Orders as the API shows them."""
from depot.formats import instant
from depot.models import Order


def to_response(order: Order, lines: list) -> dict:
    """The whole order. `lines` are its lines with their products, in line order."""
    return {
        "id": order.id,
        "number": order.number,
        "status": order.status,
        "customerId": order.customer_id,
        "customerName": order.customer.full_name,
        "placedAt": instant(order.placed_at),
        "reservedUntil": instant(order.reserved_until),
        "paidAt": instant(order.paid_at),
        "cancelledAt": instant(order.cancelled_at),
        "pickedAt": instant(order.picked_at),
        "shippedAt": instant(order.shipped_at),
        "carrier": order.carrier,
        "trackingCode": order.tracking_code,
        "shipTo": {"name": order.ship_name, "line1": order.ship_line1, "city": order.ship_city,
                   "postalCode": order.ship_postal_code},
        "lines": [{"id": line.id, "productId": line.product_id, "sku": line.product.sku, "name": line.product.name,
                   "quantity": line.quantity, "unitPriceCents": line.unit_price_cents,
                   "lineTotalCents": line.line_total_cents} for line in lines],
        "subtotalCents": order.subtotal_cents,
        "shippingCents": order.shipping_cents,
        "totalCents": order.total_cents,
    }


def to_summary(order: Order, lines: list) -> dict:
    """An order in a list, built from the order and its lines."""
    return {
        "id": order.id,
        "number": order.number,
        "status": order.status,
        "customerName": order.customer.full_name,
        "placedAt": instant(order.placed_at),
        "itemCount": sum(line.quantity for line in lines),
        "totalCents": order.total_cents,
        "lines": [{"sku": line.product.sku, "quantity": line.quantity} for line in lines],
    }
