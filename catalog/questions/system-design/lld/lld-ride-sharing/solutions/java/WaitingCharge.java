/** What a rider pays for keeping the driver waiting beyond the free minutes. */
class WaitingCharge implements FareComponent {
    int freeMinutes = 0;
    int centsPerMinute = 0;

    void set(int freeMinutes, int centsPerMinute) {
        this.freeMinutes = freeMinutes;
        this.centsPerMinute = centsPerMinute;
    }

    @Override
    public long cents(Trip trip) {
        if (trip.arrivedAt < 0) return 0;
        long over = trip.pickedUpAt - trip.arrivedAt - freeMinutes;
        return over > 0 ? over * centsPerMinute : 0;
    }
}
