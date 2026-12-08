class Reservation {
    final String party;
    final int size;
    final Table table;
    final long start;
    final long end;

    Reservation(String party, int size, Table table, long start, long end) {
        this.party = party;
        this.size = size;
        this.table = table;
        this.start = start;
        this.end = end;
    }
}
