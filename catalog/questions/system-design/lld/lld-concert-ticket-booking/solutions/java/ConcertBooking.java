import java.util.List;

/** The class the tests call. It only passes calls along to the box office. */
class ConcertBooking {
    private final BoxOffice office;

    public ConcertBooking(int holdMinutes) {
        office = new BoxOffice(holdMinutes);
    }

    public boolean addSection(String show, String section, int seats, int priceCents) {
        return office.addSection(show, section, seats, priceCents);
    }

    public List<String> hold(String fan, String show, String section, int count, long at) {
        return office.hold(fan, show, section, count, at);
    }

    public List<String> buy(String fan, long at) {
        return office.buy(fan, at);
    }

    public int release(String fan, long at) {
        return office.release(fan, at);
    }

    public List<String> held(String fan, long at) {
        return office.held(fan, at);
    }

    public int freeSeats(String show, String section, long at) {
        return office.freeSeats(show, section, at);
    }

    public long revenue(String show) {
        return office.revenue(show);
    }

    public boolean setSale(String show, String kind, long opens, long closes) {
        return office.setSale(show, kind, opens, closes);
    }

    public boolean addPresaleFan(String show, String fan) {
        return office.addPresaleFan(show, fan);
    }

    public int joinWaitlist(String fan, String show, String section, int count, long at) {
        return office.joinWaitlist(fan, show, section, count, at);
    }

    public int waitlistPosition(String fan, long at) {
        return office.waitlistPosition(fan, at);
    }

    public boolean leaveWaitlist(String fan, long at) {
        return office.leaveWaitlist(fan, at);
    }
}
