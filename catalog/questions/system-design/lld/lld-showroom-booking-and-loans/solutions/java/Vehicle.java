/** One car in stock, and whether a booking holds it. */
class Vehicle {
    final String vin;
    final String model;
    final long price;
    boolean held = false;

    Vehicle(String vin, String model, long price) {
        this.vin = vin;
        this.model = model;
        this.price = price;
    }
}
