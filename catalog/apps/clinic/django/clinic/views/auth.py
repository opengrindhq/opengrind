from clinic.forms import validate
from clinic.forms.auth import LoginForm, RegisterForm
from clinic.security.current_user import current_user
from clinic.services import auth as auth_service
from clinic.views.http import allow, json_response, read_json


@allow("POST")
def register(request):
    data = validate(RegisterForm, read_json(request))
    return json_response(auth_service.register(data), status=201)


@allow("POST")
def login(request):
    data = validate(LoginForm, read_json(request))
    return json_response(auth_service.login(data))


@allow("GET")
def me(request):
    return json_response(auth_service.profile(current_user(request).user_id))
