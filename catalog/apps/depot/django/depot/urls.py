from django.urls import path

from depot.views import admin, auth, catalog, orders, reports, returns

urlpatterns = [
    path("auth/register", auth.register),
    path("auth/login", auth.login),
    path("me", auth.me),
    path("admin/users", admin.create_staff),
    path("admin/reservations/release", admin.release_reservations),
    path("categories", catalog.categories),
    path("products", catalog.products),
    path("products/<str:product_id>", catalog.product),
    path("locations", catalog.locations),
    path("stock", catalog.stock_listing),
    path("stock/adjustments", catalog.adjust),
    path("orders", orders.orders),
    path("orders/mine", orders.mine),
    path("orders/<str:order_id>", orders.detail),
    path("orders/<str:order_id>/pay", orders.pay),
    path("orders/<str:order_id>/cancel", orders.cancel),
    path("orders/<str:order_id>/pick", orders.pick),
    path("orders/<str:order_id>/ship", orders.ship),
    path("picking/queue", orders.picking_queue),
    path("returns", returns.returns),
    path("returns/<str:return_id>", returns.detail),
    path("returns/<str:return_id>/receive", returns.receive),
    path("returns/<str:return_id>/reject", returns.reject),
    path("reports/sales", reports.sales),
    path("reports/low-stock", reports.low_stock),
]
