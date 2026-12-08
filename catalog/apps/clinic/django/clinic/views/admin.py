"""The front desk's tools. Every path here is for admins only (see clinic.security.access)."""
from clinic.forms import validate
from clinic.forms.patients import InsuranceForm
from clinic.scheduler.reminders import send_due_reminders
from clinic.services import patients as patient_service
from clinic.views.http import allow, json_response, read_json


@allow("PUT")
def set_insurance(request, patient_id):
    data = validate(InsuranceForm, read_json(request))
    return json_response(patient_service.set_insurance(patient_id, data))


@allow("POST")
def run_reminders(request):
    return json_response({"sent": send_due_reminders()})
