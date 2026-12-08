import java.util.ArrayList;
import java.util.List;

/** A model's seat map: business rows first, then economy, four seats to a row. */
class Aircraft {
    /** In the order their rows come. */
    static final List<String> CABINS = List.of("business", "economy");
    private static final String LETTERS = "ABCD";

    final String model;
    final int businessRows;
    final int economyRows;

    Aircraft(String model, int businessRows, int economyRows) {
        this.model = model;
        this.businessRows = businessRows;
        this.economyRows = economyRows;
    }

    List<Seat> makeSeats() {
        List<Seat> seats = new ArrayList<>();
        int row = 1;
        for (String cabin : CABINS) {
            int rows = cabin.equals("business") ? businessRows : economyRows;
            for (int i = 0; i < rows; i++) {
                for (char letter : LETTERS.toCharArray()) {
                    seats.add(new Seat(row + "" + letter, cabin));
                }
                row++;
            }
        }
        return seats;
    }
}
