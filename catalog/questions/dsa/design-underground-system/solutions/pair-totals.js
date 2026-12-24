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
        const duration = t - tIn;
        const pair = start + "," + stationName;  // no name holds a comma, so two pairs never share a key
        if (!this.totals.has(pair)) this.totals.set(pair, [0, 0]);
        const entry = this.totals.get(pair);
        entry[0] += duration;
        entry[1]++;
    }

    getAverageTime(startStation, endStation) {
        const pair = startStation + "," + endStation;
        const [total, count] = this.totals.get(pair);
        return total / count;
    }
}
