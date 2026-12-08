from clinic.forms import validate
from clinic.forms.doctors import WorkingHoursForm
from clinic.security.current_user import current_user
from clinic.services import doctors as doctor_service
from clinic.views.http import allow, json_response, query_date, read_json


@allow("GET")
def doctor_list(request):
    return json_response(doctor_service.list_doctors(request.GET.get("specialty")))


@allow("GET")
def doctor_detail(request, doctor_id):
    return json_response(doctor_service.get(doctor_id))


@allow("GET")
def free_slots(request, doctor_id):
    return json_response(doctor_service.free_slots(doctor_id, query_date(request, "date")))


@allow("GET")
def day_list(request, doctor_id):
    return json_response(doctor_service.day_list(current_user(request), doctor_id, query_date(request, "date")))


@allow("PUT")
def working_hours(request, doctor_id):
    data = validate(WorkingHoursForm, read_json(request))
    return json_response(doctor_service.replace_hours(current_user(request), doctor_id, data))
