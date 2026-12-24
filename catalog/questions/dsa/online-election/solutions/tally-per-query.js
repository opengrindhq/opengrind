class TopVotedCandidate {
    /**
     * @param {number[]} persons
     * @param {number[]} times
     */
    constructor(persons, times) {
        this.persons = persons;
        this.times = times;
    }

    /**
     * @param {number} t
     * @return {number}
     */
    q(t) {
        // Replay the votes cast by time t, from the first one, for every query.
        const counts = new Map();
        let lead = -1, leadCount = 0;
        let i = 0;
        while (i < this.times.length && this.times[i] <= t) {
            const p = this.persons[i];
            const count = (counts.get(p) || 0) + 1;
            counts.set(p, count);
            // A tie goes to this candidate, because this vote is the newest one.
            if (count >= leadCount) {
                lead = p;
                leadCount = count;
            }
            i++;
        }
        return lead;
    }
}
