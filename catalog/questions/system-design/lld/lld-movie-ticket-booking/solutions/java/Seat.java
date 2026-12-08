/** One seat of one show: its name, row and kind, and the hold and booking that claim it. */
class Seat {
    final String name;
    final String row;
    String kind = "regular";
    Hold hold = null;
    Booking booking = null;

    Seat(String name, String row) {
        this.name = name;
        this.row = row;
    }

    boolean isFree(long now) {
        return booking == null && (hold == null || !hold.activeAt(now));
    }

    String state(long now) {
        if (booking != null) {
            return "sold";
        }
        return isFree(now) ? "free" : "held";
    }
}
