class ExamTracker {
    constructor() {
        this.records = [];
    }

    record(time, score) {
        this.records.push([time, score]);
    }

    totalScore(startTime, endTime) {
        let total = 0;
        for (const [time, score] of this.records) {
            if (startTime <= time && time <= endTime) total += score;
        }
        return total;
    }
}
