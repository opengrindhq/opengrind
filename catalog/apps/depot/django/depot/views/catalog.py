"""The shop window (categories and products, which anyone may read) and the shelves behind it (for the warehouse
staff, see depot.security.access)."""
from depot.forms import validate
from depot.forms.catalog import AdjustmentForm, NewProductForm, ProductUpdateForm
from depot.services import catalog as catalog_service
from depot.services import stock as stock_service
from depot.views.http import allow, by_method, json_response, query_id, query_int, read_json


@allow("GET")
def categories(request):
    return json_response(catalog_service.categories())


@allow("GET")
def product_list(request):
    category = query_id(request, "category")
    page = query_int(request, "page", default=1)
    size = query_int(request, "size", default=20)
    return json_response(catalog_service.search(category, request.GET.get("q"), page, size))


@allow("POST")
def create(request):
    data = validate(NewProductForm, read_json(request))
    return json_response(catalog_service.create(data), status=201)


@allow("GET")
def product_detail(request, product_id):
    return json_response(catalog_service.get(product_id))


@allow("PUT")
def update(request, product_id):
    data = validate(ProductUpdateForm, read_json(request))
    return json_response(catalog_service.update(product_id, data))


@allow("GET")
def locations(request):
    return json_response(stock_service.locations())


@allow("GET")
def stock_listing(request):
    return json_response(stock_service.listing(query_id(request, "productId")))


@allow("POST")
def adjust(request):
    data = validate(AdjustmentForm, read_json(request))
    return json_response(stock_service.adjust(data), status=201)


products = by_method(get=product_list, post=create)
product = by_method(get=product_detail, put=update)
