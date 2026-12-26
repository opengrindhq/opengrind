class EventEmitter {
    constructor() {
        // Every listener of every event, in the order added: [event, id, isOnce].
        this.log = [];
    }

    subscribe(event, listenerId) {
        this.log.push([event, listenerId, false]);
    }

    once(event, listenerId) {
        this.log.push([event, listenerId, true]);
    }

    off(event, listenerId) {
        const i = this.log.findIndex((entry) => entry[0] === event && entry[1] === listenerId);
        if (i < 0) return false;
        this.log.splice(i, 1);
        return true;
    }

    emit(event) {
        const ran = this.log.filter((entry) => entry[0] === event).map((entry) => entry[1]);
        if (ran.length > 0) {
            this.log = this.log.filter((entry) => !(entry[0] === event && entry[2]));
        }
        return ran;
    }

    listenerCount(event) {
        let count = 0;
        for (const entry of this.log) {
            if (entry[0] === event) count++;
        }
        return count;
    }
}
