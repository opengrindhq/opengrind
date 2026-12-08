class Logger {
    constructor() {
        this.lastPrinted = new Map();
    }

    shouldPrintMessage(timestamp, message) {
        const last = this.lastPrinted.get(message);
        if (last !== undefined && timestamp - last < 10) {
            return false;
        }
        this.lastPrinted.set(message, timestamp);
        return true;
    }
}
