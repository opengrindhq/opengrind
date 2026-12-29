class SORTracker {
    constructor() {
        this.places = [];  // in the order they were added
        this.asked = 0;    // how many get calls so far
    }

    /**
     * @param {string} name
     * @param {number} score
     * @return {void}
     */
    add(name, score) {
        this.places.push({name, score});
    }

    /**
     * @return {string}
     */
    get() {
        this.asked++;
        // Higher score first; on a tie, the smaller name first.
        const ranking = [...this.places].sort((a, b) => {
            if (a.score !== b.score) return b.score - a.score;
            return a.name < b.name ? -1 : 1;
        });
        return ranking[this.asked - 1].name;
    }
}
