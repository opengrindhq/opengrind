from django.db.models import Count, Q

from depot.models import Category, Location, Product


def categories_with_counts() -> list:
    """Every category by name, each with `product_count`: how many of its products are on sale."""
    return list(Category.objects.annotate(product_count=Count("products", filter=Q(products__active=True)))
                .order_by("name", "id"))


def category(category_id: int) -> Category | None:
    return Category.objects.filter(pk=category_id).first()


def product(product_id: int) -> Product | None:
    return Product.objects.filter(pk=product_id).first()


def product_with_category(product_id: int) -> Product | None:
    return Product.objects.select_related("category").filter(pk=product_id).first()


def sku_taken(sku: str) -> bool:
    return Product.objects.filter(sku=sku).exists()


def search_products(category_id: int | None, text: str | None, offset: int, limit: int) -> tuple[list, int]:
    """One page of the products on sale by name, optionally in one category and matching a search text in their
    name or SKU, and how many match in all. Either filter may be None."""
    found = Product.objects.filter(active=True)
    if category_id is not None:
        found = found.filter(category_id=category_id)
    if text is not None:
        found = found.filter(Q(name__icontains=text) | Q(sku__icontains=text))
    page = found.select_related("category").order_by("name", "id")[offset:offset + limit]
    return list(page), found.count()


def location(location_id: int) -> Location | None:
    return Location.objects.filter(pk=location_id).first()


def locations() -> list:
    return list(Location.objects.order_by("code"))


def first_location() -> Location | None:
    return Location.objects.order_by("code").first()
