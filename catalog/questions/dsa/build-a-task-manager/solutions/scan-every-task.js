class TaskManager {
    /**
     * @param {number[][]} tasks
     */
    constructor(tasks) {
        this.owner = new Map();    // task id -> user id
        this.current = new Map();  // task id -> current priority
        for (const [userId, taskId, priority] of tasks) this.add(userId, taskId, priority);
    }

    add(userId, taskId, priority) {
        this.owner.set(taskId, userId);
        this.current.set(taskId, priority);
    }

    edit(taskId, newPriority) {
        this.current.set(taskId, newPriority);
    }

    rmv(taskId) {
        this.owner.delete(taskId);
        this.current.delete(taskId);
    }

    execTop() {
        let best = -1, bestPriority = -1;
        for (const [taskId, priority] of this.current) {
            // A higher priority wins; on a tie, the higher task id wins.
            const better = priority > bestPriority || (priority === bestPriority && taskId > best);
            if (better) {
                best = taskId;
                bestPriority = priority;
            }
        }
        if (best === -1) return -1;
        const user = this.owner.get(best);
        this.owner.delete(best);
        this.current.delete(best);
        return user;
    }
}
