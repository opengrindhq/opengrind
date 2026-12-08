"""Fixed demo data for February and March 2027: four staff, four customers, nine products on five shelves, sixteen
orders in every state and two returns. The README lists it. The ids are stable because the tables start empty and
rows are inserted in this order.

It runs from a migration, so it takes that migration's models (`apps`) rather than importing them.
"""
from datetime import datetime

from django.contrib.auth.hashers import make_password

JOINED = "2027-01-10T09:00"

PEOPLE = [
    # email, name, role, password
    ("admin@depot.test", "Tess Morgan", "ADMIN", "admin-pass-1"),
    ("owen.price@depot.test", "Owen Price", "MANAGER", "manager-pass-1"),
    ("lena.brandt@depot.test", "Lena Brandt", "PICKER", "picker-pass-1"),
    ("sam.okoro@depot.test", "Sam Okoro", "PICKER", "picker-pass-1"),
    ("june.park@mail.test", "June Park", "CUSTOMER", "customer-pass-1"),
    ("marco.diaz@mail.test", "Marco Diaz", "CUSTOMER", "customer-pass-1"),
    ("aisha.bello@mail.test", "Aisha Bello", "CUSTOMER", "customer-pass-1"),
    ("tom.weber@mail.test", "Tom Weber", "CUSTOMER", "customer-pass-1"),
]

PRODUCTS = [
    # sku, name, category id, price, on sale
    ("KIT-MUG-01", "Stoneware mug", 1, 1200, True),
    ("KIT-KTL-02", "Kettle, 1.5 litres", 1, 3900, True),
    ("KIT-BRD-03", "Oak cutting board", 1, 2450, True),
    ("DSK-LMP-01", "Desk lamp", 2, 3200, True),
    ("DSK-NTB-02", "Dot-grid notebook", 2, 650, True),
    ("DSK-PEN-03", "Fountain pen", 2, 1800, True),
    ("OUT-BTL-01", "Steel water bottle", 3, 1500, True),
    ("OUT-TNT-02", "Two-person tent", 3, 12900, True),
    ("OUT-LNT-03", "Camping lantern", 3, 2200, False),
]

LOCATIONS = [
    ("A-01", "Aisle A, bay 1"),
    ("A-02", "Aisle A, bay 2"),
    ("B-01", "Aisle B, bay 1"),
    ("B-02", "Aisle B, bay 2"),
    ("C-01", "Aisle C, bulky goods"),
]

# product id, location id, on hand
SHELVES = [(1, 1, 30), (1, 4, 10), (2, 1, 8), (3, 4, 4), (3, 5, 6), (4, 2, 3), (5, 3, 50), (6, 1, 12), (7, 5, 25),
           (8, 5, 2), (9, 4, 1)]

ADDRESSES = {
    "june": ("June Park", "12 Alder Street", "Millbrook", "MB1 2AA"),
    "marco": ("Marco Diaz", "4 Quarry Lane", "Easton", "EA4 7QL"),
    "aisha": ("Aisha Bello", "88 Harbour Road", "Saltmere", "SM2 8HR"),
    "tom": ("Tom Weber", "3 Mill Court", "Millbrook", "MB3 1MC"),
}


def utc(text: str) -> datetime:
    """An instant written `2027-03-01T15:00`, in UTC."""
    return datetime.fromisoformat(text)


def load(apps):
    User = apps.get_model("depot", "User")
    Category = apps.get_model("depot", "Category")
    Product = apps.get_model("depot", "Product")
    Location = apps.get_model("depot", "Location")
    Stock = apps.get_model("depot", "Stock")
    Order = apps.get_model("depot", "Order")
    OrderLine = apps.get_model("depot", "OrderLine")
    Reservation = apps.get_model("depot", "Reservation")
    ReturnRequest = apps.get_model("depot", "ReturnRequest")
    ReturnLine = apps.get_model("depot", "ReturnLine")
    Refund = apps.get_model("depot", "Refund")
    if User.objects.exists():
        return

    hashes = {}
    users = []
    for email, name, role, password in PEOPLE:
        if password not in hashes:
            hashes[password] = make_password(password)
        users.append(User.objects.create(email=email, password_hash=hashes[password], full_name=name, role=role,
                                         created_at=utc(JOINED)))
    _, _, lena, sam, june, marco, aisha, tom = users
    customers = {june.id: "june", marco.id: "marco", aisha.id: "aisha", tom.id: "tom"}

    categories = [Category.objects.create(name=name) for name in ("Kitchen", "Desk", "Outdoor")]
    products = [Product.objects.create(sku=sku, name=name, category=categories[category - 1], price_cents=price,
                                       active=active)
                for sku, name, category, price, active in PRODUCTS]
    locations = [Location.objects.create(code=code, description=description) for code, description in LOCATIONS]
    shelves = [Stock.objects.create(product=products[p - 1], location=locations[l - 1], on_hand=on_hand)
               for p, l, on_hand in SHELVES]

    def place(customer, placed_at, *lines):
        """An order of (product id, units, unit price) lines; shipping is 495 under 5000."""
        name, line1, city, postal_code = ADDRESSES[customers[customer.id]]
        subtotal = sum(units * price for _, units, price in lines)
        shipping = 0 if subtotal >= 5000 else 495
        order = Order.objects.create(customer=customer, placed_at=utc(placed_at), ship_name=name, ship_line1=line1,
                                     ship_city=city, ship_postal_code=postal_code, subtotal_cents=subtotal,
                                     shipping_cents=shipping, total_cents=subtotal + shipping)
        order.number = f"D-{1000 + order.id}"
        order.save(update_fields=["number"])
        order.first_line = None
        for product_id, units, price in lines:
            line = OrderLine.objects.create(order=order, product=products[product_id - 1], quantity=units,
                                            unit_price_cents=price)
            order.first_line = order.first_line or line
        return order

    def pay(order, paid_at):
        order.status, order.paid_at, order.payment_reference = "PAID", utc(paid_at), f"PAY-{order.number}"

    def pick(order, picked_at, picker):
        order.status, order.picked_at, order.picked_by = "PICKED", utc(picked_at), picker

    def shipped(order, paid_at, picked_at, picker, shipped_at):
        pay(order, paid_at)
        pick(order, picked_at, picker)
        order.status, order.shipped_at = "SHIPPED", utc(shipped_at)
        order.carrier, order.tracking_code = "standard", "TRK-" + order.number[2:]
        order.save()

    def hold(order, stock_id):
        """Its one line is held on the shelf with that stock id."""
        line, shelf = order.first_line, shelves[stock_id - 1]
        shelf.reserved += line.quantity
        shelf.save(update_fields=["reserved"])
        Reservation.objects.create(order_line=line, stock=shelf, quantity=line.quantity, status="ACTIVE",
                                   created_at=order.placed_at)

    def paid(order, paid_at, stock_id):
        """Paid and waiting to be picked."""
        hold(order, stock_id)
        pay(order, paid_at)
        order.save()

    def held(order, until, stock_id):
        """Not paid yet: held until `until`."""
        hold(order, stock_id)
        order.reserved_until = utc(until)
        order.save()

    o1 = place(june, "2027-02-01T10:00", (1, 2, 1000), (5, 1, 650))
    shipped(o1, "2027-02-01T10:05", "2027-02-02T08:00", lena, "2027-02-02T15:00")
    o2 = place(marco, "2027-02-20T11:00", (8, 1, 12900))
    shipped(o2, "2027-02-20T11:02", "2027-02-22T09:00", sam, "2027-02-22T16:00")
    o3 = place(aisha, "2027-03-01T09:15", (1, 3, 1000), (2, 1, 3900))
    shipped(o3, "2027-03-01T09:20", "2027-03-02T08:30", lena, "2027-03-02T14:00")
    o4 = place(june, "2027-03-05T18:00", (4, 1, 3200), (5, 2, 650))
    shipped(o4, "2027-03-05T18:01", "2027-03-06T08:15", sam, "2027-03-06T13:00")
    o5 = place(tom, "2027-03-08T12:00", (7, 2, 1500))
    shipped(o5, "2027-03-08T12:03", "2027-03-09T08:00", lena, "2027-03-09T12:30")
    o6 = place(marco, "2027-03-09T20:00", (6, 1, 1800), (5, 1, 650))
    shipped(o6, "2027-03-09T20:04", "2027-03-10T08:40", sam, "2027-03-10T15:00")
    o7 = place(aisha, "2027-03-11T10:00", (3, 1, 2450))
    pay(o7, "2027-03-11T10:01")
    pick(o7, "2027-03-12T09:00", lena)
    o7.save()
    o8 = place(tom, "2027-03-12T14:00", (2, 1, 3900))
    paid(o8, "2027-03-12T14:05", 3)
    o9 = place(june, "2027-03-13T09:30", (1, 4, 1200))
    paid(o9, "2027-03-13T09:31", 1)
    o10 = place(marco, "2027-03-14T16:00", (7, 2, 1500))
    paid(o10, "2027-03-14T16:10", 9)
    o11 = place(aisha, "2027-03-10T08:00", (8, 1, 12900))
    o11.status, o11.cancelled_at = "CANCELLED", utc("2027-03-10T08:20")
    o11.save()
    o12 = place(tom, "2027-03-11T12:00", (4, 1, 3200))
    o12.status = "EXPIRED"
    o12.save()
    o13 = place(june, "2027-03-15T08:50", (4, 2, 3200))
    held(o13, "2027-03-15T09:20", 6)
    o14 = place(marco, "2027-03-15T08:00", (5, 3, 650))
    held(o14, "2027-03-15T08:30", 7)
    o15 = place(tom, "2027-02-25T10:00", (4, 1, 3200))
    shipped(o15, "2027-02-25T10:01", "2027-02-26T08:00", sam, "2027-02-26T11:00")
    o16 = place(aisha, "2027-03-14T18:00", (8, 1, 12900))
    paid(o16, "2027-03-14T18:02", 10)

    leaking = ReturnRequest.objects.create(order=o5, status="REQUESTED", reason="The lid leaks",
                                           requested_at=utc("2027-03-12T10:00"))
    ReturnLine.objects.create(return_request=leaking, order_line=o5.first_line, quantity=1)
    pen = ReturnRequest.objects.create(order=o6, status="REFUNDED", reason="Changed my mind",
                                       requested_at=utc("2027-03-11T09:00"), closed_at=utc("2027-03-13T11:00"),
                                       refund_cents=1800)
    ReturnLine.objects.create(return_request=pen, order_line=o6.first_line, quantity=1, resellable=True)
    Refund.objects.create(order=o6, return_request=pen, amount_cents=1800, created_at=utc("2027-03-13T11:00"))
