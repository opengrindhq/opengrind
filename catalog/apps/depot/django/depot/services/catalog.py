"""What the shop sells."""
from django.db import transaction

from depot.errors import ApiError
from depot.models import Category, Product
from depot.formats import offset_of, page_response
from depot.queries import catalog, stock


def categories() -> list:
    return [{"id": c.id, "name": c.name, "productCount": c.product_count} for c in catalog.categories_with_counts()]


def search(category_id: int | None, text: str | None, page: int, size: int) -> dict:
    """Products on sale by name, with how many of each can still be ordered."""
    wanted = None if text is None or not text.strip() else text.strip()
    found, total = catalog.search_products(category_id, wanted, offset_of(page, size), size)
    available = stock.available_for_all([p.id for p in found]) if found else {}
    return page_response(page, size, total, [to_response(p, available.get(p.id, 0)) for p in found])


def get(product_id: int) -> dict:
    return to_response(_find(product_id), stock.available_for(product_id))


@transaction.atomic
def create(data: dict) -> dict:
    if catalog.sku_taken(data["sku"]):
        raise ApiError.conflict(f"SKU {data['sku']} is taken")
    product = Product.objects.create(sku=data["sku"], name=data["name"].strip(), category=_category(data["categoryId"]),
                                     price_cents=data["priceCents"])
    return to_response(product, 0)


@transaction.atomic
def update(product_id: int, data: dict) -> dict:
    """A new price applies to orders placed from now on; orders already placed keep theirs."""
    product = _find(product_id)
    product.name = data["name"].strip()
    product.category = _category(data["categoryId"])
    product.price_cents = data["priceCents"]
    product.active = data["active"]
    product.save()
    return to_response(product, stock.available_for(product_id))


def _find(product_id: int) -> Product:
    product = catalog.product_with_category(product_id)
    if product is None:
        raise ApiError.not_found("product", product_id)
    return product


def _category(category_id: int) -> Category:
    found = catalog.category(category_id)
    if found is None:
        raise ApiError.bad_request(f"categoryId: no category {category_id}")
    return found


def to_response(product: Product, available: int) -> dict:
    """`available` is how many can still be ordered across every shelf."""
    return {"id": product.id, "sku": product.sku, "name": product.name, "categoryId": product.category_id,
            "categoryName": product.category.name, "priceCents": product.price_cents, "active": product.active,
            "available": available}
