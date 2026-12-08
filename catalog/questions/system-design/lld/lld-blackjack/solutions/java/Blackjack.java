import java.util.List;

/** The class the tests call. It only passes calls along to the table. */
class Blackjack {
    private final Table table;

    public Blackjack(int seats, int chips) {
        table = new Table(seats, chips);
    }

    public boolean loadShoe(List<String> cards) {
        return table.loadShoe(cards);
    }

    public boolean bet(int seat, int amount) {
        return table.bet(seat, amount);
    }

    public boolean deal() {
        return table.deal();
    }

    public boolean hit(int seat) {
        return table.hit(seat);
    }

    public boolean stand(int seat) {
        return table.stand(seat);
    }

    public int turn() {
        return table.turn();
    }

    public List<String> hand(int seat) {
        return table.hand(seat);
    }

    public String dealer() {
        return table.dealer();
    }

    public int chips(int seat) {
        return table.seatChips(seat);
    }

    public List<String> results(int seat) {
        return table.seatResults(seat);
    }

    public String phase() {
        return table.phase();
    }

    public boolean doubleDown(int seat) {
        return table.doubleDown(seat);
    }

    public boolean split(int seat) {
        return table.split(seat);
    }

    public boolean setRule(String name) {
        return table.setRule(name);
    }
}
