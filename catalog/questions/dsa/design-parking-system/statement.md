A parking lot has three kinds of space: big, medium and small. Each kind has a fixed number of spaces. Car type `1` is a big car, `2` is a medium car and `3` is a small car.

Build a class `ParkingSystem` with these members:

- A constructor `ParkingSystem(big, medium, small)` that sets how many spaces of each kind the lot has.
- `add_car(car_type)`: a car of that type tries to park. A car can only use a space of its own kind. If one is free, the car parks there and the method returns `true`. Otherwise it returns `false`, and nothing changes.

## Constraints

- `0 <= big, medium, small <= 1000`
- `car_type` is `1`, `2` or `3`.
- At most 1000 calls are made to `add_car`.
