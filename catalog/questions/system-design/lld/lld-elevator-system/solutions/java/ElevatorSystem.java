import java.util.List;

/** The class the tests call. It only passes calls along to the building. */
class ElevatorSystem {
    private final Building building;

    public ElevatorSystem(int floors, int cars) {
        building = new Building(floors, cars);
    }

    public boolean press(int car, int floor) {
        return building.press(car, floor);
    }

    public void tick() {
        building.tick();
    }

    public int floorOf(int car) {
        return building.floorOf(car);
    }

    public String directionOf(int car) {
        return building.directionOf(car);
    }

    public List<Integer> pending(int car) {
        return building.pendingOf(car);
    }

    public int requestCar(int floor) {
        return building.request(floor);
    }

    public boolean setPolicy(String name) {
        return building.setPolicy(name);
    }
}
