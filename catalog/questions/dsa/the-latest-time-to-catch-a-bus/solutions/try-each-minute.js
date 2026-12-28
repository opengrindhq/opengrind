function latestTimeCatchTheBus(buses, passengers, capacity) {
    const departures = [...buses].sort((a, b) => a - b);
    const people = [...passengers].sort((a, b) => a - b);
    const taken = new Set(people);
    let minute = departures[departures.length - 1] + 1;
    let seat = false;
    while (!seat) {
        minute--;
        const free = !taken.has(minute);
        if (free) {
            const queue = [...people, minute].sort((a, b) => a - b);
            const ahead = queue.indexOf(minute);
            const boarded = countBoarded(departures, queue, capacity);
            seat = ahead < boarded;  // the first `boarded` people in the queue get on
        }
    }
    return minute;
}

function countBoarded(departures, queue, capacity) {
    let boarded = 0;
    for (const bus of departures) {
        let load = 0;
        while (boarded < queue.length && queue[boarded] <= bus && load < capacity) {
            boarded++;
            load++;
        }
    }
    return boarded;
}
