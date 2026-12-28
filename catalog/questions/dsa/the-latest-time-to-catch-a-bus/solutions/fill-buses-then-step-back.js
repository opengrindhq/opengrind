function latestTimeCatchTheBus(buses, passengers, capacity) {
    const departures = [...buses].sort((a, b) => a - b);
    const people = [...passengers].sort((a, b) => a - b);
    let boarded = 0, load = 0;
    for (const bus of departures) {
        load = 0;
        while (boarded < people.length && people[boarded] <= bus && load < capacity) {
            boarded++;
            load++;
        }
    }
    let time;
    if (load < capacity) {
        time = departures[departures.length - 1];  // the last bus leaves with a seat free
    } else {
        const lastOn = people[boarded - 1];  // got the last seat of the last bus
        time = lastOn - 1;
    }
    const taken = new Set(people);
    while (taken.has(time)) time--;
    return time;
}
