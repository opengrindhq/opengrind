package com.example.depot.seed;

import java.time.Instant;
import java.util.ArrayList;
import java.util.List;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.boot.ApplicationArguments;
import org.springframework.boot.ApplicationRunner;
import org.springframework.boot.autoconfigure.condition.ConditionalOnProperty;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Component;
import org.springframework.transaction.annotation.Transactional;

import com.example.depot.model.Category;
import com.example.depot.model.Location;
import com.example.depot.model.Order;
import com.example.depot.model.OrderLine;
import com.example.depot.model.Product;
import com.example.depot.model.Refund;
import com.example.depot.model.Reservation;
import com.example.depot.model.ReturnRequest;
import com.example.depot.model.Role;
import com.example.depot.model.Stock;
import com.example.depot.model.User;
import com.example.depot.repository.CategoryRepository;
import com.example.depot.repository.LocationRepository;
import com.example.depot.repository.OrderRepository;
import com.example.depot.repository.ProductRepository;
import com.example.depot.repository.RefundRepository;
import com.example.depot.repository.ReservationRepository;
import com.example.depot.repository.ReturnRequestRepository;
import com.example.depot.repository.StockRepository;
import com.example.depot.repository.UserRepository;

/**
 * Fixed demo data for February and March 2027: four staff, four customers, nine products on five
 * shelves, sixteen orders in every state and two returns. The README lists it. The ids are stable
 * because the database starts empty and rows are inserted in this order.
 */
@Component
@ConditionalOnProperty(name = "depot.seed.enabled", havingValue = "true", matchIfMissing = true)
public class DataSeeder implements ApplicationRunner {

    private static final Logger log = LoggerFactory.getLogger(DataSeeder.class);

    private final UserRepository users;
    private final CategoryRepository categories;
    private final ProductRepository products;
    private final LocationRepository locations;
    private final StockRepository stock;
    private final OrderRepository orders;
    private final ReservationRepository reservations;
    private final ReturnRequestRepository returns;
    private final RefundRepository refunds;
    private final PasswordEncoder passwordEncoder;

    private final List<User> user = new ArrayList<>();
    private final List<Product> product = new ArrayList<>();
    private final List<Location> location = new ArrayList<>();
    private final List<Stock> shelf = new ArrayList<>();
    private final List<Order> order = new ArrayList<>();

    public DataSeeder(UserRepository users, CategoryRepository categories, ProductRepository products,
            LocationRepository locations, StockRepository stock, OrderRepository orders,
            ReservationRepository reservations, ReturnRequestRepository returns, RefundRepository refunds,
            PasswordEncoder passwordEncoder) {
        this.users = users;
        this.categories = categories;
        this.products = products;
        this.locations = locations;
        this.stock = stock;
        this.orders = orders;
        this.reservations = reservations;
        this.returns = returns;
        this.refunds = refunds;
        this.passwordEncoder = passwordEncoder;
    }

    @Override
    @Transactional
    public void run(ApplicationArguments args) {
        if (users.count() > 0) {
            return;
        }
        people();
        catalogue();
        shelves();
        history();
        log.info("loaded the demo data");
    }

    private void people() {
        Instant joined = at("2027-01-10T09:00:00Z");
        String[][] rows = {
            {"admin@depot.test", "Tess Morgan", "ADMIN", "admin-pass-1"},
            {"owen.price@depot.test", "Owen Price", "MANAGER", "manager-pass-1"},
            {"lena.brandt@depot.test", "Lena Brandt", "PICKER", "picker-pass-1"},
            {"sam.okoro@depot.test", "Sam Okoro", "PICKER", "picker-pass-1"},
            {"june.park@mail.test", "June Park", "CUSTOMER", "customer-pass-1"},
            {"marco.diaz@mail.test", "Marco Diaz", "CUSTOMER", "customer-pass-1"},
            {"aisha.bello@mail.test", "Aisha Bello", "CUSTOMER", "customer-pass-1"},
            {"tom.weber@mail.test", "Tom Weber", "CUSTOMER", "customer-pass-1"},
        };
        for (String[] row : rows) {
            user.add(users.save(new User(row[0], passwordEncoder.encode(row[3]), row[1], Role.valueOf(row[2]),
                    joined)));
        }
    }

    private void catalogue() {
        Category kitchen = categories.save(new Category("Kitchen"));
        Category desk = categories.save(new Category("Desk"));
        Category outdoor = categories.save(new Category("Outdoor"));
        product.add(products.save(new Product("KIT-MUG-01", "Stoneware mug", kitchen, 1200)));
        product.add(products.save(new Product("KIT-KTL-02", "Kettle, 1.5 litres", kitchen, 3900)));
        product.add(products.save(new Product("KIT-BRD-03", "Oak cutting board", kitchen, 2450)));
        product.add(products.save(new Product("DSK-LMP-01", "Desk lamp", desk, 3200)));
        product.add(products.save(new Product("DSK-NTB-02", "Dot-grid notebook", desk, 650)));
        product.add(products.save(new Product("DSK-PEN-03", "Fountain pen", desk, 1800)));
        product.add(products.save(new Product("OUT-BTL-01", "Steel water bottle", outdoor, 1500)));
        product.add(products.save(new Product("OUT-TNT-02", "Two-person tent", outdoor, 12900)));
        Product lantern = new Product("OUT-LNT-03", "Camping lantern", outdoor, 2200);
        lantern.update(lantern.getName(), outdoor, 2200, false);
        product.add(products.save(lantern));
    }

    private void shelves() {
        location.add(locations.save(new Location("A-01", "Aisle A, bay 1")));
        location.add(locations.save(new Location("A-02", "Aisle A, bay 2")));
        location.add(locations.save(new Location("B-01", "Aisle B, bay 1")));
        location.add(locations.save(new Location("B-02", "Aisle B, bay 2")));
        location.add(locations.save(new Location("C-01", "Aisle C, bulky goods")));
        int[][] rows = {
            // product, location, on hand (ids from 1)
            {1, 1, 30}, {1, 4, 10}, {2, 1, 8}, {3, 4, 4}, {3, 5, 6}, {4, 2, 3}, {5, 3, 50}, {6, 1, 12},
            {7, 5, 25}, {8, 5, 2}, {9, 4, 1},
        };
        for (int[] row : rows) {
            shelf.add(stock.save(new Stock(product.get(row[0] - 1), location.get(row[1] - 1), row[2])));
        }
    }

    private void history() {
        User lena = user.get(2);
        User sam = user.get(3);
        User june = user.get(4);
        User marco = user.get(5);
        User aisha = user.get(6);
        User tom = user.get(7);

        Order o1 = place(june, "2027-02-01T10:00:00Z", line(1, 2, 1000), line(5, 1, 650));
        shipped(o1, "2027-02-01T10:05:00Z", "2027-02-02T08:00:00Z", lena, "2027-02-02T15:00:00Z");
        Order o2 = place(marco, "2027-02-20T11:00:00Z", line(8, 1, 12900));
        shipped(o2, "2027-02-20T11:02:00Z", "2027-02-22T09:00:00Z", sam, "2027-02-22T16:00:00Z");
        Order o3 = place(aisha, "2027-03-01T09:15:00Z", line(1, 3, 1000), line(2, 1, 3900));
        shipped(o3, "2027-03-01T09:20:00Z", "2027-03-02T08:30:00Z", lena, "2027-03-02T14:00:00Z");
        Order o4 = place(june, "2027-03-05T18:00:00Z", line(4, 1, 3200), line(5, 2, 650));
        shipped(o4, "2027-03-05T18:01:00Z", "2027-03-06T08:15:00Z", sam, "2027-03-06T13:00:00Z");
        Order o5 = place(tom, "2027-03-08T12:00:00Z", line(7, 2, 1500));
        shipped(o5, "2027-03-08T12:03:00Z", "2027-03-09T08:00:00Z", lena, "2027-03-09T12:30:00Z");
        Order o6 = place(marco, "2027-03-09T20:00:00Z", line(6, 1, 1800), line(5, 1, 650));
        shipped(o6, "2027-03-09T20:04:00Z", "2027-03-10T08:40:00Z", sam, "2027-03-10T15:00:00Z");
        Order o7 = place(aisha, "2027-03-11T10:00:00Z", line(3, 1, 2450));
        o7.markPaid(at("2027-03-11T10:01:00Z"), "PAY-" + o7.getNumber());
        o7.markPicked(at("2027-03-12T09:00:00Z"), lena);
        Order o8 = place(tom, "2027-03-12T14:00:00Z", line(2, 1, 3900));
        paid(o8, "2027-03-12T14:05:00Z", 3);
        Order o9 = place(june, "2027-03-13T09:30:00Z", line(1, 4, 1200));
        paid(o9, "2027-03-13T09:31:00Z", 1);
        Order o10 = place(marco, "2027-03-14T16:00:00Z", line(7, 2, 1500));
        paid(o10, "2027-03-14T16:10:00Z", 9);
        Order o11 = place(aisha, "2027-03-10T08:00:00Z", line(8, 1, 12900));
        o11.cancel(at("2027-03-10T08:20:00Z"));
        Order o12 = place(tom, "2027-03-11T12:00:00Z", line(4, 1, 3200));
        o12.expire();
        Order o13 = place(june, "2027-03-15T08:50:00Z", line(4, 2, 3200));
        held(o13, "2027-03-15T09:20:00Z", 6);
        Order o14 = place(marco, "2027-03-15T08:00:00Z", line(5, 3, 650));
        held(o14, "2027-03-15T08:30:00Z", 7);
        Order o15 = place(tom, "2027-02-25T10:00:00Z", line(4, 1, 3200));
        shipped(o15, "2027-02-25T10:01:00Z", "2027-02-26T08:00:00Z", sam, "2027-02-26T11:00:00Z");
        Order o16 = place(aisha, "2027-03-14T18:00:00Z", line(8, 1, 12900));
        paid(o16, "2027-03-14T18:02:00Z", 10);

        ReturnRequest leaking = new ReturnRequest(o5, "The lid leaks", at("2027-03-12T10:00:00Z"));
        leaking.addLine(o5.getLines().get(0), 1);
        returns.save(leaking);
        ReturnRequest pen = new ReturnRequest(o6, "Changed my mind", at("2027-03-11T09:00:00Z"));
        pen.addLine(o6.getLines().get(0), 1).inspected(true);
        pen.refunded(at("2027-03-13T11:00:00Z"), 1800);
        returns.save(pen);
        refunds.save(new Refund(o6, pen, 1800, at("2027-03-13T11:00:00Z")));
    }

    private record Line(int product, int quantity, int unitPriceCents) {
    }

    private static Line line(int productId, int quantity, int unitPriceCents) {
        return new Line(productId, quantity, unitPriceCents);
    }

    private static final String[][] ADDRESSES = {
        {"June Park", "12 Alder Street", "Millbrook", "MB1 2AA"},
        {"Marco Diaz", "4 Quarry Lane", "Easton", "EA4 7QL"},
        {"Aisha Bello", "88 Harbour Road", "Saltmere", "SM2 8HR"},
        {"Tom Weber", "3 Mill Court", "Millbrook", "MB3 1MC"},
    };

    private Order place(User customer, String placedAt, Line... lines) {
        String[] to = ADDRESSES[user.indexOf(customer) - 4];
        Order placed = new Order(customer, at(placedAt), to[0], to[1], to[2], to[3]);
        int subtotal = 0;
        for (Line l : lines) {
            placed.addLine(product.get(l.product() - 1), l.quantity(), l.unitPriceCents());
            subtotal += l.quantity() * l.unitPriceCents();
        }
        placed.setTotals(subtotal, subtotal >= 5000 ? 0 : 495);
        orders.saveAndFlush(placed);
        placed.assignNumber();
        order.add(placed);
        return placed;
    }

    private void shipped(Order o, String paidAt, String pickedAt, User picker, String shippedAt) {
        o.markPaid(at(paidAt), "PAY-" + o.getNumber());
        o.markPicked(at(pickedAt), picker);
        o.markShipped(at(shippedAt), "standard", "TRK-" + o.getNumber().substring(2));
    }

    /** Paid and waiting to be picked: its one line is held on the shelf with that stock id. */
    private void paid(Order o, String paidAt, int stockId) {
        hold(o, stockId);
        o.markPaid(at(paidAt), "PAY-" + o.getNumber());
    }

    /** Not paid yet: held until {@code until}. */
    private void held(Order o, String until, int stockId) {
        hold(o, stockId);
        o.holdUntil(at(until));
    }

    private void hold(Order o, int stockId) {
        OrderLine line = o.getLines().get(0);
        Stock on = shelf.get(stockId - 1);
        on.reserve(line.getQuantity());
        reservations.save(new Reservation(line, on, line.getQuantity(), o.getPlacedAt()));
    }

    private static Instant at(String instant) {
        return Instant.parse(instant);
    }
}
