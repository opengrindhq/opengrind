class Seat {
    static final String FREE = "free";
    static final String HELD = "held";
    static final String SOLD = "sold";

    final String name;
    String state = FREE;

    Seat(String name) {
        this.name = name;
    }
}
