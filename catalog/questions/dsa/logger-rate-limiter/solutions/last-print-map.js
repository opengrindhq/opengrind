class Logger {
    constructor() {
        this.lastPrinted = new Map();  // message -> the time it last printed
    }

    shouldPrintMessage(timestamp, message) {
        const last = this.lastPrinted.get(message);
        if (last !== undefined) {
            const gap = timestamp - last;
            if (gap < 10) return false;
        }
        this.lastPrinted.set(message, timestamp);
        return true;
    }
}
