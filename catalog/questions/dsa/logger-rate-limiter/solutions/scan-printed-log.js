class Logger {
    constructor() {
        this.printed = [];  // every print so far, as [time, message], oldest first
    }

    shouldPrintMessage(timestamp, message) {
        for (let i = 0; i < this.printed.length; i++) {
            const [printedAt, text] = this.printed[i];
            const gap = timestamp - printedAt;
            if (text === message && gap < 10) {
                return false;
            }
        }
        this.printed.push([timestamp, message]);
        return true;
    }
}
