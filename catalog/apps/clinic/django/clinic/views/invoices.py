from clinic.forms import validate
from clinic.forms.invoices import CreateInvoiceForm
from clinic.security.current_user import current_user
from clinic.services import invoices as invoice_service
from clinic.views.http import allow, json_response, read_json


@allow("POST")
def create(request):
    data = validate(CreateInvoiceForm, read_json(request))
    return json_response(invoice_service.create(current_user(request), data), status=201)


@allow("GET")
def mine(request):
    return json_response(invoice_service.mine(current_user(request)))


@allow("GET")
def detail(request, invoice_id):
    return json_response(invoice_service.get(current_user(request), invoice_id))


@allow("POST")
def issue(request, invoice_id):
    return json_response(invoice_service.issue(invoice_id))


@allow("POST")
def pay(request, invoice_id):
    return json_response(invoice_service.pay(current_user(request), invoice_id))


@allow("POST")
def void(request, invoice_id):
    return json_response(invoice_service.void(invoice_id))
