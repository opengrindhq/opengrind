from depot.forms import validate
from depot.forms.returns import NewReturnForm, ReceiveForm, RejectForm
from depot.models import ReturnStatus
from depot.security.current_user import current_user
from depot.services import returns as return_service
from depot.views.http import allow, by_method, json_response, query_choice, query_int, read_json


@allow("POST")
def request_return(request):
    data = validate(NewReturnForm, read_json(request))
    return json_response(return_service.request(current_user(request), data), status=201)


@allow("GET")
def return_list(request):
    status = query_choice(request, "status", ReturnStatus.values)
    page = query_int(request, "page", default=1)
    size = query_int(request, "size", default=20)
    return json_response(return_service.list_returns(status, page, size))


@allow("GET")
def detail(request, return_id):
    return json_response(return_service.get(current_user(request), return_id))


@allow("POST")
def receive(request, return_id):
    """The body is optional: without one, every line is taken as resellable."""
    body = read_json(request, optional=True)
    data = validate(ReceiveForm, {} if body is None else body)
    return json_response(return_service.receive(return_id, data["lines"] or []))


@allow("POST")
def reject(request, return_id):
    data = validate(RejectForm, read_json(request))
    return json_response(return_service.reject(return_id, data["note"]))


returns = by_method(get=return_list, post=request_return)
