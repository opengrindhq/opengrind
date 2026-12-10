class EventEmitter {
    constructor() {
        // For each event, its listeners in the order added: [id, isOnce].
        this.listeners = new Map();
    }

    add(event, listenerId, isOnce) {
        if (!this.listeners.has(event)) this.listeners.set(event, []);
        this.listeners.get(event).push([listenerId, isOnce]);
    }

    subscribe(event, listenerId) {
        this.add(event, listenerId, false);
    }

    once(event, listenerId) {
        this.add(event, listenerId, true);
    }

    off(event, listenerId) {
        const list = this.listeners.get(event);
        if (!list) return false;
        const i = list.findIndex((entry) => entry[0] === listenerId);
        if (i < 0) return false;
        list.splice(i, 1);
        return true;
    }

    emit(event) {
        const list = this.listeners.get(event);
        if (!list) return [];
        const ran = list.map((entry) => entry[0]);
        this.listeners.set(event, list.filter((entry) => !entry[1]));
        return ran;
    }

    listenerCount(event) {
        const list = this.listeners.get(event);
        return list ? list.length : 0;
    }
}
