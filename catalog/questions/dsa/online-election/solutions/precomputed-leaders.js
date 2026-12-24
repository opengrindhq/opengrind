class TopVotedCandidate {
    /**
     * @param {number[]} persons
     * @param {number[]} times
     */
    constructor(persons, times) {
        this.times = times;
        this.leaders = [];
        const counts = new Map();
        let lead = -1, leadCount = 0;
        for (let i = 0; i < persons.length; i++) {
            const p = persons[i];
            const count = (counts.get(p) || 0) + 1;
            counts.set(p, count);
            // A tie goes to this candidate, because this vote is the newest one.
            if (count >= leadCount) {
                lead = p;
                leadCount = count;
            }
            this.leaders.push(lead);
        }
    }

    /**
     * @param {number} t
     * @return {number}
     */
    q(t) {
        // The last vote cast at or before t decides the leader at time t. It is always between lo and hi.
        let lo = 0, hi = this.times.length - 1;
        while (lo < hi) {
            const mid = (lo + hi + 1) >> 1;
            if (this.times[mid] <= t) lo = mid;
            else hi = mid - 1;
        }
        return this.leaders[lo];
    }
}
