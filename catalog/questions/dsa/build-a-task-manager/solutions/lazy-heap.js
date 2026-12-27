// JavaScript has no built-in heap, so this keeps a small binary max-heap of [priority, task id] pairs.
class TaskManager {
    /**
     * @param {number[][]} tasks
     */
    constructor(tasks) {
        this.owner = new Map();    // task id -> user id
        this.current = new Map();  // task id -> current priority
        this.heap = [];            // stale entries stay until they reach the top
        for (const [userId, taskId, priority] of tasks) this.add(userId, taskId, priority);
    }

    add(userId, taskId, priority) {
        this.owner.set(taskId, userId);
        this.current.set(taskId, priority);
        this.push([priority, taskId]);
    }

    edit(taskId, newPriority) {
        this.current.set(taskId, newPriority);
        this.push([newPriority, taskId]);
    }

    rmv(taskId) {
        this.owner.delete(taskId);
        this.current.delete(taskId);
    }

    execTop() {
        while (this.heap.length > 0) {
            const [priority, taskId] = this.heap[0];
            const now = this.current.get(taskId);  // undefined once the task has run or been removed
            this.pop();
            if (now === priority) {
                const userId = this.owner.get(taskId);
                this.owner.delete(taskId);
                this.current.delete(taskId);
                return userId;
            }
        }
        return -1;
    }

    // A larger priority comes first; on a tie, a larger task id comes first.
    before(a, b) {
        return a[0] > b[0] || (a[0] === b[0] && a[1] > b[1]);
    }

    push(item) {
        const h = this.heap;
        h.push(item);
        let i = h.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!this.before(h[i], h[parent])) break;
            [h[i], h[parent]] = [h[parent], h[i]];
            i = parent;
        }
    }

    pop() {
        const h = this.heap;
        const top = h[0];
        const last = h.pop();
        if (h.length > 0) {
            h[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let best = i;
                if (l < h.length && this.before(h[l], h[best])) best = l;
                if (r < h.length && this.before(h[r], h[best])) best = r;
                if (best === i) break;
                [h[i], h[best]] = [h[best], h[i]];
                i = best;
            }
        }
        return top;
    }
}
