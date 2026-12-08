import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The warehouse's stock ledger: the calls the warehouse screens make. */
public class InventoryLedger {
    private final Map<String, Stock> stock = new HashMap<>();
    private final Map<String, CostHistory> history = new HashMap<>();
    private final List<Shipment> shipments = new ArrayList<>(); // shipment number n is shipments.get(n - 1)
    private String lastDay = ""; // the day of the latest move; days are YYYY-MM-DD, so they compare as text

    /** Records a receipt of quantity units of item at unitCost dollars each. False if nothing was recorded. */
    public boolean receive(String day, String item, int quantity, String unitCost) {
        if (quantity < 1 || !inOrder(day)) return false;
        long mills;
        try {
            mills = Money.parseCost(unitCost);
        } catch (Money.CostException e) {
            return false;
        }
        stockOf(item).receive(day, quantity, mills);
        lastDay = day;
        return true;
    }

    /**
     * Ships quantities.get(i) units of items.get(i), oldest stock first, all or nothing. Returns the shipment's cost in
     * cents, or -1 if nothing was shipped.
     */
    public int ship(String day, List<String> items, List<Integer> quantities) {
        if (items.isEmpty() || items.size() != quantities.size() || !inOrder(day)) return -1;
        for (int i = 0; i < items.size(); i++) {
            if (quantities.get(i) < 1 || onHand(items.get(i)) < quantities.get(i)) return -1;
        }
        Shipment shipment = new Shipment(shipments.size() + 1, day);
        for (int i = 0; i < items.size(); i++) {
            String item = items.get(i);
            List<Piece> pieces = stockOf(item).take(quantities.get(i));
            shipment.add(item, pieces);
            long cost = 0;
            for (Piece piece : pieces) cost += piece.cost();
            historyOf(item).record(day, cost);
        }
        shipments.add(shipment);
        lastDay = day;
        return (int) shipment.cost();
    }

    /**
     * A customer sends back quantity units of item from a shipment, by its number. Returns what the units cost, in cents,
     * or -1 if the return was refused.
     */
    public int returnUnits(String day, int shipment, String item, int quantity) {
        if (shipment < 1 || shipment > shipments.size() || !inOrder(day)) return -1;
        Shipment found = shipments.get(shipment - 1);
        if (!found.canReturn(item, quantity)) return -1;
        Stock shelf = stockOf(item);
        Lot lot = new Lot(day, quantity, shelf.receiptMills, "return");
        shelf.add(lot);
        found.returned.merge(item, quantity, Integer::sum);
        long cost = Money.pieceCost(quantity, lot.unitMills);
        historyOf(item).record(day, -cost);
        lastDay = day;
        return (int) cost;
    }

    /**
     * A stock count found counted units of item on the shelf, and the ledger is corrected to match. Units missing are
     * written off, oldest first; extra units join the shelf at the latest receipt's cost. False if nothing was recorded.
     */
    public boolean count(String day, String item, int counted) {
        if (counted < 0 || !inOrder(day)) return false;
        Stock shelf = stockOf(item);
        if (counted < shelf.onHand) {
            shelf.take(shelf.onHand - counted);
        } else if (counted > shelf.onHand) {
            shelf.add(new Lot(day, counted - shelf.onHand, shelf.receiptMills, "count"));
        }
        lastDay = day;
        return true;
    }

    public int onHand(String item) {
        Stock found = stock.get(item);
        return found == null ? 0 : found.onHand;
    }

    /** What the item's units on the shelf are worth, in cents. */
    public int value(String item) {
        Stock found = stock.get(item);
        return found == null ? 0 : (int) found.value();
    }

    /** The cost of the item's units shipped from day start to day end, less the cost of its units returned then. */
    public int costOfGoods(String item, String start, String end) {
        CostHistory found = history.get(item);
        if (found == null || !Days.isDay(start) || !Days.isDay(end)) return 0;
        return (int) found.between(start, end);
    }

    /** Whether a move on this day can be recorded: a real day, and none before the latest move. */
    private boolean inOrder(String day) {
        return Days.isDay(day) && day.compareTo(lastDay) >= 0;
    }

    private Stock stockOf(String item) {
        return stock.computeIfAbsent(item, Stock::new);
    }

    private CostHistory historyOf(String item) {
        return history.computeIfAbsent(item, k -> new CostHistory());
    }
}
