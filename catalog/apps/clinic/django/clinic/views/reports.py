from clinic.services import reports as report_service
from clinic.views.http import allow, json_response, query_date


@allow("GET")
def daily(request):
    return json_response(report_service.daily(query_date(request, "date")))


@allow("GET")
def missed(request):
    return json_response(report_service.missed(query_date(request, "from"), query_date(request, "to")))


@allow("GET")
def revenue(request):
    return json_response(report_service.revenue(query_date(request, "from"), query_date(request, "to")))
