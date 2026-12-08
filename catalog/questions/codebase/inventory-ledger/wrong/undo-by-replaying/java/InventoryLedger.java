import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The warehouse's stock ledger: the calls the warehouse screens make. */
public class InventoryLedger {
    /** One recorded move, with what undoing it needs. */
    private static class Move {
        final String kind; // "receipt", "shipment", "return" or "count"
        final String day;
        final String item;
        long receiptMills;       // a receipt: the latest receipt's cost before it
        Shipment shipment;       // a return: the shipment it came back from
        int quantity, lotsAdded; // a return: how many units, and how many lots it added
        List<Piece> writtenOff;  // a count that found fewer: what it took
        int firstBefore;
        boolean added;           // a count that found more
        Runnable call;

        Move(String kind, String day, String item) {
            this.kind = kind;
            this.day = day;
            this.item = item;
        }
    }

    private final Map<String, Stock> stock = new HashMap<>();
    private final Map<String, CostHistory> history = new HashMap<>();
    private final List<Shipment> shipments = new ArrayList<>(); // shipment number n is shipments.get(n - 1)
    private final List<Move> moves = new ArrayList<>(); // every move still standing, oldest first; days compare as text

    /** Records a receipt of quantity units of item at unitCost dollars each. False if nothing was recorded. */
    public boolean receive(String day, String item, int quantity, String unitCost) {
        if (quantity < 1 || !inOrder(day)) return false;
        long mills;
        try {
            mills = Money.parseCost(unitCost);
        } catch (Money.CostException e) {
            return false;
        }
        Stock shelf = stockOf(item);
        Move move = new Move("receipt", day, item);
        move.receiptMills = shelf.receiptMills;
        moves.add(move);
        move.call = () -> receive(day, item, quantity, unitCost);
        shelf.receive(day, quantity, mills);
        return true;
    }

    /**
     * Ships quantities.get(i) units of items.get(i), oldest stock first, all or nothing. Returns the shipment's cost in
     * cents, or -1 if nothing was shipped.
     */
    public int ship(String day, List<String> items, List<Integer> quantities) {
        if (items.isEmpty() || items.size() != quantities.size() || !inOrder(day)) return -1;
        Map<String, Integer> wanted = new HashMap<>();
        for (int i = 0; i < items.size(); i++) {
            if (quantities.get(i) < 1) return -1;
            wanted.merge(items.get(i), quantities.get(i), Integer::sum);
        }
        for (Map.Entry<String, Integer> line : wanted.entrySet()) {
            if (onHand(line.getKey()) < line.getValue()) return -1;
        }
        Shipment shipment = new Shipment(shipments.size() + 1, day);
        for (int i = 0; i < items.size(); i++) {
            String item = items.get(i);
            Stock shelf = stockOf(item);
            int firstBefore = shelf.first;
            List<Piece> pieces = shelf.take(quantities.get(i));
            shipment.add(item, pieces, firstBefore);
            long cost = 0;
            for (Piece piece : pieces) cost += piece.cost();
            historyOf(item).record(day, cost);
        }
        shipments.add(shipment);
        moves.add(new Move("shipment", day, null));
        moves.get(moves.size() - 1).call = () -> ship(day, items, quantities);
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
        long cost = 0;
        List<Piece> back = found.comingBack(item, quantity);
        for (Piece piece : back) {
            shelf.add(new Lot(day, piece.units, piece.lot.unitMills, "return"));
            cost += piece.cost();
        }
        found.returned.merge(item, quantity, Integer::sum);
        historyOf(item).record(day, -cost);
        Move move = new Move("return", day, item);
        move.shipment = found;
        move.quantity = quantity;
        move.lotsAdded = back.size();
        moves.add(move);
        move.call = () -> returnUnits(day, shipment, item, quantity);
        return (int) cost;
    }

    /**
     * A stock count found counted units of item on the shelf, and the ledger is corrected to match. Units missing are
     * written off, oldest first; extra units join the shelf at the latest receipt's cost. False if nothing was recorded.
     */
    public boolean count(String day, String item, int counted) {
        if (counted < 0 || !inOrder(day)) return false;
        Stock shelf = stockOf(item);
        Move move = new Move("count", day, item);
        if (counted < shelf.onHand) {
            move.firstBefore = shelf.first;
            move.writtenOff = shelf.take(shelf.onHand - counted);
        } else if (counted > shelf.onHand) {
            shelf.add(new Lot(day, counted - shelf.onHand, shelf.receiptMills, "count"));
            move.added = true;
        }
        moves.add(move);
        move.call = () -> count(day, item, counted);
        return true;
    }

    /** Takes back the latest move still standing and returns its kind, or "" when there is none. */
    public String undo() {
        if (moves.isEmpty()) return "";
        List<Runnable> log = new ArrayList<>();
        for (int i = 0; i < moves.size() - 1; i++) log.add(moves.get(i).call);
        String kind = moves.get(moves.size() - 1).kind;
        stock.clear();
        history.clear();
        shipments.clear();
        moves.clear();
        for (Runnable call : log) call.run();
        return kind;
    }

    public String undoOne() {
        if (moves.isEmpty()) return "";
        Move move = moves.remove(moves.size() - 1);
        switch (move.kind) {
            case "receipt" -> {
                Stock shelf = stock.get(move.item);
                shelf.dropLast();
                shelf.receiptMills = move.receiptMills;
            }
            case "shipment" -> {
                Shipment shipment = shipments.remove(shipments.size() - 1);
                for (int i = shipment.lines.size() - 1; i >= 0; i--) {
                    Shipment.Line line = shipment.lines.get(i);
                    stock.get(line.item).putBack(line.pieces, line.firstBefore);
                    history.get(line.item).dropLast();
                }
            }
            case "return" -> {
                Stock shelf = stock.get(move.item);
                for (int i = 0; i < move.lotsAdded; i++) shelf.dropLast();
                move.shipment.returned.merge(move.item, -move.quantity, Integer::sum);
                history.get(move.item).dropLast();
            }
            default -> {
                if (move.writtenOff != null) stock.get(move.item).putBack(move.writtenOff, move.firstBefore);
                else if (move.added) stock.get(move.item).dropLast();
            }
        }
        return move.kind;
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

    /** Whether a move on this day can be recorded: a real day, and none before the latest move still standing. */
    private boolean inOrder(String day) {
        return Days.isDay(day) && (moves.isEmpty() || day.compareTo(moves.get(moves.size() - 1).day) >= 0);
    }

    private Stock stockOf(String item) {
        return stock.computeIfAbsent(item, Stock::new);
    }

    private CostHistory historyOf(String item) {
        return history.computeIfAbsent(item, k -> new CostHistory());
    }
}
