function latestTimeCatchTheBus(buses, passengers, capacity) {
    const bus = [...buses].sort((a, b) => a - b);
    const people = [...passengers].sort((a, b) => a - b);
    let boarded = 0, load = 0;
    for (const departure of bus) {
        load = 0;
        while (boarded < people.length && people[boarded] <= departure && load < capacity) {
            boarded++;
            load++;
        }
    }
    let time = load < capacity ? bus[bus.length - 1] : people[boarded - 1] - 1;
    const taken = new Set(people);
    while (taken.has(time)) time--;
    return time;
}
