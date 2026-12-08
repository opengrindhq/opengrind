# Depot: warehouse and order service

The backend of a small online shop's warehouse. Customers browse the catalogue and place orders; an order holds
its stock for 30 minutes while the customer pays, and a scheduled job releases holds that run out. Pickers take
paid orders off the shelves and ship them. Customers send goods back, and managers receive the returns, restock
what can be sold again and refund the rest of the money.

Express 5 and plain JavaScript (CommonJS), nothing else: routers that return JSON, services that hold the rules,
repositories over an in-memory store, signed bearer tokens checked by a middleware, and request bodies checked by
hand. Every start begins from the same demo data (see [Seed data](#seed-data)).

## Running it

```
npm install
npm start      # serves on port 8080 (PORT changes it) and runs the release job beside it
npm test       # the test suite
```

Node 22.12 or later. The data lives in memory, so every start is the demo data again.

Settings live in `src/config/settings.js`. The ones you are most likely to touch, with the environment variable
that sets each, where there is one; `createApp(options)` takes any of them too:

| Setting | Default | Meaning |
|---|---|---|
| `clockFixedInstant` (`DEPOT_CLOCK_FIXED_INSTANT`) | empty | Freezes the clock at an instant, such as `2027-03-15T09:00:00Z`. Empty means the real clock. |
| `tokenSecret` (`DEPOT_TOKEN_SECRET`) | a dev value | The key tokens are signed with. Set your own outside development. |
| `tokenTtlMs` | 8 hours | How long a token lasts. |
| `reservationHoldMs` | 30 minutes | How long a new order holds its stock while the customer pays. |
| `releaseEnabled` (`DEPOT_RELEASE_ENABLED`) | on | Lets `npm start` run the job that releases holds that ran out. |
| `releaseIntervalMs` | 1 minute | How often that job runs. |
| `shippingFeeCents` | `495` | The shipping fee. |
| `shippingFreeFromCents` | `5000` | Orders whose goods come to at least this ship free. |
| `returnWindowDays` | `30` | How long after shipping goods may be returned. |
| `seed` (`DEPOT_SEED`) | on | Loads the demo data at start. |
| `passwordCost` | `16384` | scrypt's cost for password hashes. The tests lower it. |

The HTTP-level tests make their app with `testClient()` from `test/support/depot.js`: the clock is fixed at
**Monday 15 March 2027, 09:00 UTC**, the release job's timer is off (`createApp()` never starts it; only
`npm start` does), passwords hash at a low cost so that a sign-up takes a millisecond, and each call makes a new app
with its own store, so each test starts from the seed data. Requests go to the app in memory with
`light-my-request`; nothing listens on a port.

The store counts its accesses: every read or write of a table is one, and one access stands for one database
query. Call `client.resetQueries()`, make a request, then read `client.queries()`. Checking the token takes none.

## Code layout

```
src/
  app.js          createApp(): wires everything together
  server.js       listens on a port, starts the release job
  config/         the settings, the clock
  security/       tokens, passwords, the authentication middleware, the access rules, the signed-in user
  routes/         HTTP endpoints, one router per area
  forms/          request bodies and their checks
  services/       the rules: checkout, orders, fulfilment, returns, reports
  repositories/   the in-memory store and its reads and writes, one module per record
  models/         the records and their states
  errors.js       ApiError and the JSON error handler
  scheduler/      the job that releases expired holds
  util/           paging, days, how times are written, the logger
  seed/           the demo data
test/             the app's own tests; support/ makes a test app
```

## Conventions

- **Money** is in cents, as whole numbers: `"priceCents": 1200` is 12.00. Nothing is ever rounded.
- **Times** are UTC instants such as `2027-03-15T09:30:00Z`. Report days are UTC days, written `2027-03-15`.
- **Auth.** Send `Authorization: Bearer <token>` with the token from `POST /api/auth/login`. Roles are `CUSTOMER`,
  `PICKER`, `MANAGER` and `ADMIN`. A manager may do everything a picker may; an admin everything a manager may,
  and also manage accounts.
- **Pages.** A list that can grow takes `page` (from 1) and `size` (1 to 50) and answers
  `{"page": 1, "size": 20, "total": 16, "items": [...]}`.
- **Errors.** Every error is JSON `{"error": "<message>"}`:

| Status | When |
|---|---|
| 400 | The request is invalid. A validation error names the field: `{"error": "lines[0].quantity: must be greater than or equal to 1"}`. |
| 401 | No token, a bad one or an expired one: `{"error": "authentication required"}`; a failed login: `{"error": "invalid email or password"}`. |
| 403 | The role or the user may not do this: `{"error": "forbidden"}` from the security rules, or a reason from the service. |
| 404 | No such record (`{"error": "order 99 not found"}`) or endpoint. |
| 409 | The request clashes with the current state: not enough stock, an order in the wrong state, a return already closed. |

## Stock and checkout

- Stock is kept per product and shelf (a **location** such as `A-01`). `onHand` is what is on the shelf;
  `reserved` is the part of it held for orders not yet picked; `available` is the difference. A product's
  availability is the sum over its shelves.
- An order may hold up to 20 lines of 1 to 99 units each. Two lines of the same product count as one.
- Each line is priced at the product's current price, which the line keeps from then on. Shipping is
  `depot.shipping.fee-cents`, or nothing when the goods come to `depot.shipping.free-from-cents` or more.
- An order for more than is available is refused with a 409 and holds nothing.
- Placing an order holds its stock until `placedAt` plus `depot.reservations.hold` (`reservedUntil`). The hold
  takes from the product's shelves in location-code order: as much as each shelf has available, then the next.
- The customer pays before the hold runs out, and the stock stays held until the order is picked. After that the
  order can't be paid: the release job (or `POST /api/admin/reservations/release`) expires it and frees its stock.
- A reserved or paid order can be cancelled by its customer or a manager. Its stock is freed, and a paid order is
  refunded in full.

## Fulfilment

Paid orders wait in the picking queue, longest-paid first, each with the shelves its stock is held on. Picking an
order takes the held units off those shelves (`onHand` and `reserved` both go down). A picked order is shipped with
a carrier and a tracking code.

## Returns and refunds

- A customer may return units of a shipped order up to `depot.returns.window-days` days after it shipped. Units
  already on their way back or refunded can't be returned again; units of a rejected return can.
- A manager receives the parcel and says, line by line, whether the goods can be sold again (a line left out can).
  Those go back on the product's first shelf by location code; the rest are written off.
- The refund is what the customer paid for every returned unit, fit to sell or not: the order line's unit price,
  not today's price. Shipping is refunded as well with the return that brings back every unit of the order.
- A manager may instead reject a return that hasn't been received.

## API

Roles: **anyone** needs no token; **signed in** is any role; **staff** is `PICKER`, `MANAGER` or `ADMIN`;
**managers** is `MANAGER` or `ADMIN`. "Own" means the customer the order or return belongs to.

### Accounts

#### `POST /api/auth/register` (anyone)

Signs up a customer. Staff accounts are made by an admin.

```json
{"email": "kim.lowe@mail.test", "password": "at-least-8", "fullName": "Kim Lowe"}
```

`201` with the profile (below). `400` for a bad field; `409` if the email is taken. Emails are stored in lower case,
and signing in ignores case.

#### `POST /api/auth/login` (anyone)

`{"email": "...", "password": "..."}` → `200`
`{"token": "...", "expiresAt": "2027-03-15T17:00:00Z", "userId": 5, "role": "CUSTOMER"}`; `401` if they don't match.

#### `GET /api/me` (signed in)

`200` `{"userId": 5, "email": "june.park@mail.test", "fullName": "June Park", "role": "CUSTOMER"}`.

#### `POST /api/admin/users` (ADMIN)

`{"email": "...", "password": "...", "fullName": "...", "role": "PICKER"}` → `201` the profile. The role is
`PICKER`, `MANAGER` or `ADMIN`; `400` for `CUSTOMER`; `409` if the email is taken.

### Catalogue

#### `GET /api/categories` (anyone)

`200` `[{"id": 2, "name": "Desk", "productCount": 3}]`: every category, by name. `productCount` counts products on
sale, and is 0 for a category with none.

#### `GET /api/products?category=&q=&page=1&size=20` (anyone)

`200` a page of the products on sale, by name, optionally in one category (its id) and with `q` anywhere in the
name or the SKU, in any case:

```json
{"id": 4, "sku": "DSK-LMP-01", "name": "Desk lamp", "categoryId": 2, "categoryName": "Desk",
 "priceCents": 3200, "active": true, "available": 1}
```

#### `GET /api/products/{id}` (anyone)

`200` one product as above, also one that is no longer on sale (`"active": false`); `404`.

#### `POST /api/products` (managers)

`{"sku": "KIT-TPT-04", "name": "Teapot", "categoryId": 1, "priceCents": 2800}` → `201` the product. A SKU is three
capitals, a dash, three capitals, a dash and two digits. `409` if the SKU is taken.

#### `PUT /api/products/{id}` (managers)

`{"name": "...", "categoryId": 1, "priceCents": 2800, "active": true}` → `200` the product. A new price applies to
orders placed from then on. `404`.

### Stock

#### `GET /api/locations` (staff)

`200` `[{"id": 1, "code": "A-01", "description": "Aisle A, bay 1"}]`, by code.

#### `GET /api/stock?productId=` (staff)

`200` every shelf's stock, or one product's, by SKU and then location code:

```json
[{"id": 4, "productId": 3, "sku": "KIT-BRD-03", "locationId": 4, "locationCode": "B-02",
  "onHand": 4, "reserved": 0, "available": 4}]
```

#### `POST /api/stock/adjustments` (managers)

A count correction: `{"productId": 4, "locationId": 3, "delta": 5, "reason": "found behind B-01"}`. `delta` is added
to `onHand` and is not 0; a shelf the product isn't on yet is created. `201` the shelf's stock as above. `409` when
it would leave less on the shelf than is held for orders.

### Orders

#### `POST /api/orders` (CUSTOMER)

```json
{"lines": [{"productId": 4, "quantity": 1}],
 "shipTo": {"name": "June Park", "line1": "12 Alder Street", "city": "Millbrook", "postalCode": "MB1 2AA"}}
```

`201` the order (below), `RESERVED` until `reservedUntil`. `400` for a bad field or a product not on sale; `409` when
there isn't enough of a product: `{"error": "not enough DSK-LMP-01 in stock: 1 left"}`.

An order:

```json
{"id": 17, "number": "D-1017", "status": "RESERVED", "customerId": 5, "customerName": "June Park",
 "placedAt": "2027-03-15T09:00:00Z", "reservedUntil": "2027-03-15T09:30:00Z", "paidAt": null,
 "cancelledAt": null, "pickedAt": null, "shippedAt": null, "carrier": null, "trackingCode": null,
 "shipTo": {"name": "June Park", "line1": "12 Alder Street", "city": "Millbrook", "postalCode": "MB1 2AA"},
 "lines": [{"id": 21, "productId": 4, "sku": "DSK-LMP-01", "name": "Desk lamp", "quantity": 1,
            "unitPriceCents": 3200, "lineTotalCents": 3200}],
 "subtotalCents": 3200, "shippingCents": 495, "totalCents": 3695}
```

Statuses: `RESERVED`, `PAID`, `PICKED`, `SHIPPED`, `CANCELLED`, `EXPIRED`.

#### `GET /api/orders?status=&page=1&size=20` (staff)

`200` a page of every order, or those with one status, newest first. Each is a summary:

```json
{"id": 13, "number": "D-1013", "status": "RESERVED", "customerName": "June Park",
 "placedAt": "2027-03-15T08:50:00Z", "itemCount": 2, "totalCents": 6400,
 "lines": [{"sku": "DSK-LMP-01", "quantity": 2}]}
```

`itemCount` is the number of units on the order. `400` for an unknown status.

#### `GET /api/orders/mine?page=1&size=10` (CUSTOMER)

`200` a page of the customer's own orders, newest first, as summaries.

#### `GET /api/orders/{id}` (own, staff)

`200` the order; `403` for another customer's; `404`.

#### `POST /api/orders/{id}/pay` (own)

`{"paymentReference": "PAY-7731"}` → `200` the order, `PAID`. `409` unless it is `RESERVED` and its hold hasn't run
out.

#### `POST /api/orders/{id}/cancel` (own, managers)

`200` the order, `CANCELLED`; its stock is freed and a paid order refunded in full. `409` unless it is `RESERVED`
or `PAID`.

### Fulfilment

#### `GET /api/picking/queue` (staff)

`200` the paid orders, longest-paid first:

```json
[{"orderId": 8, "number": "D-1008", "customerName": "Tom Weber", "paidAt": "2027-03-12T14:05:00Z",
  "picks": [{"lineId": 12, "sku": "KIT-KTL-02", "name": "Kettle, 1.5 litres", "locationCode": "A-01",
             "quantity": 1}]}]
```

#### `POST /api/orders/{id}/pick` (staff)

`200` the order, `PICKED`, with its held units taken off the shelves. `409` unless it is `PAID`.

#### `POST /api/orders/{id}/ship` (staff)

`{"carrier": "standard", "trackingCode": "TRK-1017"}` → `200` the order, `SHIPPED`. `409` unless it is `PICKED`.

### Returns

#### `POST /api/returns` (CUSTOMER)

```json
{"orderId": 3, "reason": "Too many mugs", "lines": [{"lineId": 4, "quantity": 2}]}
```

`lineId` is the order line's id. `201` the return (below), `REQUESTED`. `400` for a line not on the order; `403` for
another customer's order; `409` for an order that isn't shipped, after the return window, or for more units than
can still be returned.

A return:

```json
{"id": 3, "orderId": 3, "orderNumber": "D-1003", "status": "REQUESTED", "reason": "Too many mugs",
 "requestedAt": "2027-03-15T09:00:00Z", "closedAt": null, "note": null, "refundCents": null,
 "lines": [{"lineId": 4, "sku": "KIT-MUG-01", "quantity": 2, "unitPriceCents": 1000, "resellable": null}]}
```

Statuses: `REQUESTED`, `REFUNDED`, `REJECTED`.

#### `GET /api/returns?status=&page=1&size=20` (managers)

`200` a page of every return, or those with one status, newest first. Each is a summary: `id`, `orderId`,
`orderNumber`, `status`, `reason`, `requestedAt` and `refundCents`. `400` for an unknown status.

#### `GET /api/returns/{id}` (own, managers)

`200` the return; `403` for anyone else; `404`.

#### `POST /api/returns/{id}/receive` (managers)

The parcel has arrived. The body is optional: `{"lines": [{"lineId": 4, "resellable": false}]}`. `200` the return,
`REFUNDED`, with `refundCents` and each line's `resellable`. `400` for a line not on the return; `409` unless it is
`REQUESTED`.

#### `POST /api/returns/{id}/reject` (managers)

`{"note": "No fault found"}` → `200` the return, `REJECTED`, with the note. `400` without a note; `404`; `409`
unless it is `REQUESTED`.

### Reports (managers)

#### `GET /api/reports/sales?from=2027-03-01&to=2027-03-15`

Both days included. `200`
`{"from": "2027-03-01", "to": "2027-03-15", "orders": 9, "revenueCents": 47365, "refundsCents": 1800, "netCents": 45565}`:
the orders paid in those days and their totals, less every refund made in those days.

#### `GET /api/reports/low-stock?threshold=5`

`200` `[{"productId": 4, "sku": "DSK-LMP-01", "name": "Desk lamp", "available": 1}]`: products with no more than
`threshold` available, by SKU.

### Admin

#### `POST /api/admin/reservations/release` (ADMIN)

Runs the release job now: `200` `{"released": 1}`, the number of orders it expired.

## Seed data

Every password below is the role's: `customer-pass-1`, `picker-pass-1`, `manager-pass-1`, `admin-pass-1`.

| User id | Name | Email | Role |
|---|---|---|---|
| 1 | Tess Morgan | admin@depot.test | ADMIN |
| 2 | Owen Price | owen.price@depot.test | MANAGER |
| 3 | Lena Brandt | lena.brandt@depot.test | PICKER |
| 4 | Sam Okoro | sam.okoro@depot.test | PICKER |
| 5 | June Park | june.park@mail.test | CUSTOMER |
| 6 | Marco Diaz | marco.diaz@mail.test | CUSTOMER |
| 7 | Aisha Bello | aisha.bello@mail.test | CUSTOMER |
| 8 | Tom Weber | tom.weber@mail.test | CUSTOMER |

Categories: 1 Kitchen, 2 Desk, 3 Outdoor. Locations: 1 `A-01`, 2 `A-02`, 3 `B-01`, 4 `B-02`, 5 `C-01`.

| Product id | SKU | Name | Price | Stock (on hand / reserved) |
|---|---|---|---|---|
| 1 | KIT-MUG-01 | Stoneware mug | 1200 | A-01 30/4, B-02 10/0 |
| 2 | KIT-KTL-02 | Kettle, 1.5 litres | 3900 | A-01 8/1 |
| 3 | KIT-BRD-03 | Oak cutting board | 2450 | B-02 4/0, C-01 6/0 |
| 4 | DSK-LMP-01 | Desk lamp | 3200 | A-02 3/2 |
| 5 | DSK-NTB-02 | Dot-grid notebook | 650 | B-01 50/3 |
| 6 | DSK-PEN-03 | Fountain pen | 1800 | A-01 12/0 |
| 7 | OUT-BTL-01 | Steel water bottle | 1500 | C-01 25/2 |
| 8 | OUT-TNT-02 | Two-person tent | 12900 | C-01 2/1 |
| 9 | OUT-LNT-03 | Camping lantern (no longer sold) | 2200 | B-02 1/0 |

The stock ids follow the rows of that table, shelf by shelf: 1 is the mugs on A-01, 11 the lanterns. The mug cost
1000 until 5 March, so older orders paid that.

| Order | Customer | Placed (2027, UTC) | Status | Lines (line id: product × units at price) | Total |
|---|---|---|---|---|---|
| D-1001 | June | 1 Feb 10:00 | shipped 2 Feb | 1: mug × 2 at 1000, 2: notebook × 1 | 3145 |
| D-1002 | Marco | 20 Feb 11:00 | shipped 22 Feb | 3: tent × 1 | 12900 |
| D-1003 | Aisha | 1 Mar 09:15 | shipped 2 Mar | 4: mug × 3 at 1000, 5: kettle × 1 | 6900 |
| D-1004 | June | 5 Mar 18:00 | shipped 6 Mar | 6: lamp × 1, 7: notebook × 2 | 4995 |
| D-1005 | Tom | 8 Mar 12:00 | shipped 9 Mar | 8: bottle × 2 | 3495 |
| D-1006 | Marco | 9 Mar 20:00 | shipped 10 Mar | 9: pen × 1, 10: notebook × 1 | 2945 |
| D-1007 | Aisha | 11 Mar 10:00 | picked 12 Mar | 11: board × 1 | 2945 |
| D-1008 | Tom | 12 Mar 14:00 | paid | 12: kettle × 1, held on A-01 | 4395 |
| D-1009 | June | 13 Mar 09:30 | paid | 13: mug × 4 at 1200, held on A-01 | 5295 |
| D-1010 | Marco | 14 Mar 16:00 | paid | 14: bottle × 2, held on C-01 | 3495 |
| D-1011 | Aisha | 10 Mar 08:00 | cancelled before paying | 15: tent × 1 | 12900 |
| D-1012 | Tom | 11 Mar 12:00 | expired | 16: lamp × 1 | 3695 |
| D-1013 | June | 15 Mar 08:50 | reserved until 09:20 | 17: lamp × 2, held on A-02 | 6400 |
| D-1014 | Marco | 15 Mar 08:00 | reserved until 08:30, not yet released | 18: notebook × 3, held on B-01 | 2445 |
| D-1015 | Tom | 25 Feb 10:00 | shipped 26 Feb | 19: lamp × 1 | 3695 |
| D-1016 | Aisha | 14 Mar 18:00 | paid | 20: tent × 1, held on C-01 | 12900 |

Order ids are the numbers less 1000. Every order is paid a few minutes after it is placed; the totals include
495 shipping under 5000.

| Return | Order | Status | Lines | Refund |
|---|---|---|---|---|
| 1 | D-1005 (Tom), requested 12 Mar, "The lid leaks" | requested | line 8: bottle × 1 | |
| 2 | D-1006 (Marco), requested 11 Mar, "Changed my mind" | refunded 13 Mar | line 9: pen × 1, restocked | 1800 |

## Known issues

Logged, not scheduled. Leave them alone unless a ticket asks for them.

- Signing in with an email that has no account answers sooner than with a wrong password, because no password
  is checked; the difference tells someone which emails have accounts.
- The release job reads every reserved order on each run and checks the hold in memory. Fine at our size; it won't
  be at ten times it.
- The low-stock report lists products that are no longer sold.
