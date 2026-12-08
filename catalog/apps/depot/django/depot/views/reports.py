"""Managers only (see depot.security.access)."""
from depot.services import reports as report_service
from depot.views.http import allow, json_response, query_date, query_int


@allow("GET")
def sales(request):
    start, end = query_date(request, "from"), query_date(request, "to")
    return json_response(report_service.sales(start, end))


@allow("GET")
def low_stock(request):
    return json_response(report_service.low_stock(query_int(request, "threshold", default=5)))
