import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Owns the tables in the order they were added, and knows which party sits where. */
class Floor {
    private final Map<String, Table> tables = new LinkedHashMap<>();
    private final Map<String, Table> seated = new HashMap<>();

    boolean addTable(String name, int seats) {
        if (name.isEmpty() || seats < 1 || tables.containsKey(name)) {
            return false;
        }
        tables.put(name, new Table(name, seats));
        return true;
    }

    List<Table> allTables() {
        return new ArrayList<>(tables.values());
    }

    Table table(String name) {
        return tables.get(name);
    }

    Table tableOf(String party) {
        return seated.get(party);
    }

    void occupy(Table table, String party) {
        table.party = party;
        seated.put(party, table);
    }

    Table vacate(String party) {
        Table table = seated.remove(party);
        if (table != null) {
            table.party = null;
        }
        return table;
    }

    List<String> freeNames() {
        List<String> names = new ArrayList<>();
        for (Table table : tables.values()) {
            if (table.party == null) {
                names.add(table.name);
            }
        }
        return names;
    }
}
