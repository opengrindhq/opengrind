class UndergroundSystem {
    constructor() {
        this.tappedIn = new Map();  // rider id -> [station, time of tap-in]
        this.totals = new Map();  // "start,end" -> [sum of trip durations, number of trips]
    }

    checkIn(id, stationName, t) {
        this.tappedIn.set(id, [stationName, t]);
    }

    checkOut(id, stationName, t) {
        const [start, tIn] = this.tappedIn.get(id);
        this.tappedIn.delete(id);
        const key = start + "," + stationName;
        if (!this.totals.has(key)) this.totals.set(key, [0, 0]);
        const entry = this.totals.get(key);
        entry[0] += t - tIn;
        entry[1]++;
    }

    getAverageTime(startStation, endStation) {
        const [sum, count] = this.totals.get(startStation + "," + endStation);
        return sum / count;
    }
}
