from django.db.models import F, Sum
from django.db.models.functions import Coalesce

from depot.models import Product, Reservation, ReservationStatus, Stock


def available_for(product_id: int) -> int:
    """How many of a product can still be sold: what is on its shelves less what is held for orders."""
    total = Stock.objects.filter(product_id=product_id).aggregate(
        available=Coalesce(Sum(F("on_hand") - F("reserved")), 0))
    return total["available"]


def available_for_all(product_ids: list) -> dict:
    """available_for for many products in one query, by product id. A product with no shelf is left out."""
    rows = (Stock.objects.filter(product_id__in=product_ids).values("product_id")
            .annotate(available=Sum(F("on_hand") - F("reserved"))).order_by())
    return {row["product_id"]: row["available"] for row in rows}


def shelves(product_id: int) -> list:
    """The product's shelves in pick order (by location code)."""
    return list(Stock.objects.filter(product_id=product_id).select_related("location").order_by("location__code"))


def shelf(product_id: int, location_id: int) -> Stock | None:
    return Stock.objects.filter(product_id=product_id, location_id=location_id).first()


def listing(product_id: int | None) -> list:
    """Every shelf, or one product's, with the product and the location, by SKU and then location."""
    found = Stock.objects.select_related("product", "location")
    if product_id is not None:
        found = found.filter(product_id=product_id)
    return list(found.order_by("product__sku", "location__code"))


def low_stock(threshold: int) -> list:
    """Products whose stock that can still be sold is at or below the threshold, by SKU, each with `available`."""
    return list(Product.objects
                .annotate(available=Coalesce(Sum(F("shelves__on_hand") - F("shelves__reserved")), 0))
                .filter(available__lte=threshold)
                .order_by("sku"))


def active_reservations(order_ids: list) -> list:
    """The reservations of some orders that are still ACTIVE, with their shelves and lines, in pick order."""
    return list(Reservation.objects
                .filter(order_line__order_id__in=order_ids, status=ReservationStatus.ACTIVE)
                .select_related("stock__location", "order_line__product")
                .order_by("order_line__order_id", "stock__location__code", "order_line_id"))
