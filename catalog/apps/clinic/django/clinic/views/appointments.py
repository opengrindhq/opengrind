from clinic.forms import validate
from clinic.forms.appointments import BookingForm, CompleteForm, NoShowForm, RescheduleForm
from clinic.security.current_user import current_user
from clinic.services import appointments as appointment_service
from clinic.services import visit_outcomes
from clinic.views.http import allow, json_response, query_int, read_json


@allow("POST")
def book(request):
    data = validate(BookingForm, read_json(request))
    return json_response(appointment_service.book(current_user(request), data), status=201)


@allow("GET")
def mine(request):
    page = query_int(request, "page", default=1, minimum=1)
    size = query_int(request, "size", default=10, minimum=1, maximum=50)
    # The API counts pages from 1; the service counts them from 0.
    return json_response(appointment_service.mine(current_user(request), page - 1, size))


@allow("GET")
def detail(request, appointment_id):
    return json_response(appointment_service.get(current_user(request), appointment_id))


@allow("POST")
def reschedule(request, appointment_id):
    data = validate(RescheduleForm, read_json(request))
    return json_response(appointment_service.reschedule(current_user(request), appointment_id, data["startsAt"]))


@allow("POST")
def cancel(request, appointment_id):
    return json_response(appointment_service.cancel(current_user(request), appointment_id))


@allow("POST")
def complete(request, appointment_id):
    data = validate(CompleteForm, read_json(request, optional=True))
    return json_response(visit_outcomes.complete(current_user(request), appointment_id, data["note"]))


@allow("POST")
def no_show(request, appointment_id):
    data = validate(NoShowForm, read_json(request, optional=True))
    return json_response(visit_outcomes.mark_no_show(current_user(request), appointment_id, data["note"],
                                                     data["chargeFee"]))
