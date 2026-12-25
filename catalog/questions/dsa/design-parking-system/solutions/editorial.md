## Count the parked cars of each size on every call

Each car needs a yes or no as soon as it arrives. The answer depends on what earlier cars did, so the object has to remember something between calls. The question is how much.

The simplest way is to remember every car. Keep a list with the type of each car that has parked. When a car arrives, go through the list and count the cars of its type. If that count is below the number of spaces of its kind, the car parks and joins the list.

The picture below runs this on the fourth example. Watch the bracket: it covers the entries each call reads.

<figure data-figure="search-parked"></figure>

It is correct, because the list holds exactly the cars in the lot. But every call reads the whole list, and the list grows with each car that parks. With `n` cars parked, one call costs O(n) time, and the list takes O(n) space.

Most of that reading is about cars of other kinds, which can't change the answer. Even the cars of the right kind only matter for how many there are.

## One count of free spaces per size

A car needs just one fact: is a space of its own kind free? So keep the number of free spaces for each kind, and nothing else. That is three numbers, set by the constructor.

When a car arrives, look at the number for its kind. Above zero, the car parks and the number drops by one. At zero, the car is turned away and nothing changes.

The picture below plays the same calls. Watch the small and medium cars that are turned away while other rows still have free spaces.

<figure data-figure="free-counts"></figure>

### Why it's correct

Each number starts at the size of its row, when every space is free. It drops by one exactly when a car takes a space of that kind. No car leaves, and no car uses another kind's space, so nothing else can change it. The number is therefore always the true count of free spaces.

Three slips break it:

- **Letting a car use a larger space.** With one big, one medium and no small space, a small car must be turned away. The free spaces are not its kind.
- **Letting in one car too many.** With one big space, the second big car must be refused. Check for "above zero", and take one away even when the last space goes.
- **Reading the wrong number.** Car types start at 1 and list positions start at 0. The number for a type sits at position `car_type - 1`.

### Cost

Each call reads one number and changes at most one, so it takes O(1) time however many cars have parked. The object holds three numbers, so it takes O(1) space.
