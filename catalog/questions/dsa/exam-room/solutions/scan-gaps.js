class ExamRoom {
    /**
     * @param {number} n
     */
    constructor(n) {
        this.n = n;
        this.students = [];     // seats taken, ascending
    }

    /**
     * @return {number}
     */
    seat() {
        const s = this.students;
        let p = 0;
        if (s.length > 0) {
            let best = -1;
            p = -1;
            if (s[0] > 0) {
                best = s[0];
                p = 0;
            }
            for (let i = 0; i + 1 < s.length; i++) {
                const a = s[i], b = s[i + 1];
                const dist = Math.floor((b - a) / 2);   // the middle seat, this far from the nearer student
                const mid = a + dist;
                if (b - a >= 2 && dist > best) {
                    best = dist;
                    p = mid;
                }
            }
            const last = s[s.length - 1];
            if (last < this.n - 1 && this.n - 1 - last > best) p = this.n - 1;
        }
        let at = 0;
        while (at < s.length && s[at] < p) at++;
        s.splice(at, 0, p);
        return p;
    }

    /**
     * @param {number} p
     * @return {void}
     */
    leave(p) {
        this.students.splice(this.students.indexOf(p), 1);
    }
}
