from depot.forms import validate
from depot.forms.orders import CheckoutForm, PayForm, ShipForm
from depot.models import OrderStatus
from depot.security.current_user import current_user
from depot.services import checkout as checkout_service
from depot.services import fulfilment
from depot.services import orders as order_service
from depot.views.http import allow, by_method, json_response, query_choice, query_int, read_json


@allow("POST")
def checkout(request):
    data = validate(CheckoutForm, read_json(request))
    return json_response(checkout_service.checkout(current_user(request).customer_id(), data), status=201)


@allow("GET")
def order_list(request):
    status = query_choice(request, "status", OrderStatus.values)
    page = query_int(request, "page", default=1)
    size = query_int(request, "size", default=20)
    return json_response(order_service.list_orders(status, page, size))


@allow("GET")
def mine(request):
    page = query_int(request, "page", default=1)
    size = query_int(request, "size", default=10)
    return json_response(order_service.mine(current_user(request), page, size))


@allow("GET")
def detail(request, order_id):
    return json_response(order_service.get(current_user(request), order_id))


@allow("POST")
def pay(request, order_id):
    data = validate(PayForm, read_json(request))
    return json_response(order_service.pay(current_user(request), order_id, data["paymentReference"]))


@allow("POST")
def cancel(request, order_id):
    return json_response(order_service.cancel(current_user(request), order_id))


@allow("GET")
def picking_queue(request):
    return json_response(fulfilment.queue())


@allow("POST")
def pick(request, order_id):
    return json_response(fulfilment.pick(current_user(request), order_id))


@allow("POST")
def ship(request, order_id):
    data = validate(ShipForm, read_json(request))
    return json_response(fulfilment.ship(order_id, data["carrier"], data["trackingCode"]))


orders = by_method(get=order_list, post=checkout)
