/** A base, plus a price for each unit driven and each minute ridden. */
class MeteredFare implements FareComponent {
    int baseCents = 0;
    int centsPerUnit = 0;
    int centsPerMinute = 0;

    void set(int baseCents, int centsPerUnit, int centsPerMinute) {
        this.baseCents = baseCents;
        this.centsPerUnit = centsPerUnit;
        this.centsPerMinute = centsPerMinute;
    }

    @Override
    public long cents(Trip trip) {
        long minutes = trip.droppedOffAt - trip.pickedUpAt;
        return baseCents + trip.distance * centsPerUnit + minutes * centsPerMinute;
    }
}
