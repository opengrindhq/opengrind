class TicketType {
    final String kind;
    final int priceCents;
    final int quota;
    int sold = 0;

    TicketType(String kind, int priceCents, int quota) {
        this.kind = kind;
        this.priceCents = priceCents;
        this.quota = quota;
    }

    boolean soldOut() {
        return sold >= quota;
    }
}
