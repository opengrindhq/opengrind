class UndergroundSystem {
    constructor() {
        this.tappedIn = new Map();  // rider id -> [station, time of tap-in]
        this.trips = [];  // [start station, end station, duration] for every finished trip
    }

    checkIn(id, stationName, t) {
        this.tappedIn.set(id, [stationName, t]);
    }

    checkOut(id, stationName, t) {
        const [start, tIn] = this.tappedIn.get(id);
        this.tappedIn.delete(id);
        const duration = t - tIn;
        this.trips.push([start, stationName, duration]);
    }

    getAverageTime(startStation, endStation) {
        // Read every finished trip, and add up the times of those that went this way.
        let total = 0;
        let count = 0;
        for (const [start, end, time] of this.trips) {
            if (start === startStation && end === endStation) {
                total += time;
                count++;
            }
        }
        return total / count;
    }
}
