import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class Restaurant {
    private final Floor floor = new Floor();
    private final Host host = new Host(floor);
    private final Kitchen kitchen = new Kitchen(floor);

    public Restaurant() {
    }

    public boolean addTable(String table, int seats) {
        return floor.addTable(table, seats);
    }

    public String seat(String party, int size, long at) {
        return tableName(host.seat(party, size, at));
    }

    public String leave(String party, long at) {
        return tableName(host.leave(party, at));
    }

    public String tableOf(String party) {
        return tableName(floor.tableOf(party));
    }

    public List<String> freeTables() {
        return floor.freeNames();
    }

    public String reserve(String party, int size, long start, long end) {
        return tableName(host.reserve(party, size, start, end));
    }

    public boolean cancel(String party) {
        return host.cancel(party);
    }

    public String seatReserved(String party, long at) {
        return tableName(host.seatReserved(party, at));
    }

    public int joinWaitlist(String party, int size) {
        return host.join(party, size);
    }

    public List<String> waiting() {
        return host.waiting();
    }

    public boolean giveUp(String party) {
        return host.giveUp(party);
    }

    public boolean addItem(String item, String station) {
        return kitchen.addItem(item, station);
    }

    public List<String> sendOrder(String table, String key, List<String> items) {
        return kitchen.send(table, key, items);
    }

    public List<String> queue(String station) {
        return kitchen.queue(station);
    }

    public String complete(String station) {
        return kitchen.complete(station);
    }

    private static String tableName(Table table) {
        return table == null ? "" : table.name;
    }
}
