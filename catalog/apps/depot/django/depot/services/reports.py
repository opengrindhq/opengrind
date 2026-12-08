"""Figures for the managers."""
from datetime import date, datetime, time, timedelta

from depot.errors import ApiError
from depot.formats import day
from depot.queries import orders, returns, stock


def sales(start_day: date, end_day: date) -> dict:
    """Orders paid between two days (both included) and what they came to, less what was refunded in those days,
    whichever orders the refunds were for."""
    if end_day < start_day:
        raise ApiError.bad_request("to: must not be before from")
    # Report days are UTC days: from the start of the first to the start of the day after the last.
    start = datetime.combine(start_day, time())
    end = datetime.combine(end_day + timedelta(days=1), time())
    paid = orders.sales_between(start, end)
    revenue = paid["revenue_cents"] or 0
    refunded = returns.refunded_between(start, end)
    return {"from": day(start_day), "to": day(end_day), "orders": paid["orders"], "revenueCents": revenue,
            "refundsCents": refunded, "netCents": revenue - refunded}


def low_stock(threshold: int) -> list:
    """Products with no more than `threshold` left to sell, by SKU."""
    if threshold < 0:
        raise ApiError.bad_request("threshold: must be greater than or equal to 0")
    return [{"productId": p.id, "sku": p.sku, "name": p.name, "available": p.available}
            for p in stock.low_stock(threshold)]
