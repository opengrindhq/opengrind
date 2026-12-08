"""How the API writes times, days and pages. Times are UTC instants such as `2027-03-15T09:00:00Z`; report days are
UTC days, `2027-03-15`. A list that can grow is read a page at a time: `page` counts from 1, `size` is 1 to
MAX_SIZE."""
from datetime import date, datetime

from depot.errors import ApiError

MAX_SIZE = 50


def instant(value: datetime | None) -> str | None:
    if value is None:
        return None
    if value.microsecond:
        fraction = f"{value.microsecond:06d}"
        # Milliseconds when they are enough, as an instant is usually written.
        text = value.strftime("%Y-%m-%dT%H:%M:%S.") + (fraction[:3] if fraction.endswith("000") else fraction)
        return text + "Z"
    return value.strftime("%Y-%m-%dT%H:%M:%S") + "Z"


def day(value: date | None) -> str | None:
    return None if value is None else value.isoformat()


def offset_of(page: int, size: int) -> int:
    """Where the page starts; a 400 for a page below 1 or a size outside 1 to MAX_SIZE."""
    if page < 1:
        raise ApiError.bad_request("page: must be greater than or equal to 1")
    if size < 1 or size > MAX_SIZE:
        raise ApiError.bad_request(f"size: must be between 1 and {MAX_SIZE}")
    return (page - 1) * size


def page_response(page: int, size: int, total: int, items: list) -> dict:
    return {"page": page, "size": size, "total": total, "items": items}
