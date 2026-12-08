import java.util.List;

/** Adds up the fare's parts when a trip is dropped off. */
class Tariff {
    private final MeteredFare metered = new MeteredFare();
    private final WaitingCharge waiting = new WaitingCharge();
    private final List<FareComponent> components = List.of(metered, waiting);

    void setRates(int baseCents, int centsPerUnit, int centsPerMinute) {
        if (baseCents < 0 || centsPerUnit < 0 || centsPerMinute < 0) return;
        metered.set(baseCents, centsPerUnit, centsPerMinute);
    }

    void setWaiting(int freeMinutes, int centsPerMinute) {
        if (freeMinutes < 0 || centsPerMinute < 0) return;
        waiting.set(freeMinutes, centsPerMinute);
    }

    long price(Trip trip) {
        long total = 0;
        for (FareComponent component : components) {
            total += component.cents(trip);
        }
        return total;
    }
}
