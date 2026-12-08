"""Admins only (see depot.security.access)."""
from depot.forms import validate
from depot.forms.auth import StaffForm
from depot.services import auth as auth_service
from depot.services.release import release_expired
from depot.views.http import allow, json_response, read_json


@allow("POST")
def create_staff(request):
    data = validate(StaffForm, read_json(request))
    return json_response(auth_service.create_staff(data), status=201)


@allow("POST")
def release_reservations(request):
    """Runs the reservation release job now instead of waiting for its timer."""
    return json_response({"released": release_expired()})
