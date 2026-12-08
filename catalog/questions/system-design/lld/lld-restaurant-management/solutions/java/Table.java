class Table {
    final String name;
    final int seats;
    /** Who sits here, or null. */
    String party = null;

    Table(String name, int seats) {
        this.name = name;
        this.seats = seats;
    }
}
