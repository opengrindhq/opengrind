A parking lot has big, medium and small spaces, with a fixed number of each. Cars come in the same three kinds. Car type `1` is a big car, `2` is a medium car and `3` is a small car.

Build a class `ParkingSystem` with these members:

- `ParkingSystem(big, medium, small)` sets how many spaces of each kind the lot has. The lot starts empty.
- `add_car(car_type)` is called when a car of that type arrives. A car can only use a space of its own kind. If one is free, the car parks there and the method returns `true`. Otherwise the car is turned away and the method returns `false`.

Cars that park never leave.

The picture shows the first example: the lot, and the cars in the order they arrive.

<figure data-figure="question"></figure>

## Constraints

- `0 <= big, medium, small <= 1000`
- `car_type` is `1`, `2` or `3`.
- At most 1000 calls are made to `add_car`.
