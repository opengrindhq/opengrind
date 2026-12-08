from depot.forms import validate
from depot.forms.auth import LoginForm, RegisterForm
from depot.security.current_user import current_user
from depot.services import auth as auth_service
from depot.views.http import allow, json_response, read_json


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
    return json_response(auth_service.me(current_user(request)))
