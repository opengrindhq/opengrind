from clinic.security.current_user import current_user
from clinic.services import patients as patient_service
from clinic.views.http import allow, json_response


@allow("GET")
def detail(request, patient_id):
    return json_response(patient_service.get(current_user(request), patient_id))


@allow("GET")
def attendance(request, patient_id):
    return json_response(patient_service.attendance(current_user(request), patient_id))
