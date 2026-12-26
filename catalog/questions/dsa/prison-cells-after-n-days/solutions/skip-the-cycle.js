/**
 * @param {number[]} cells
 * @param {number} n
 * @return {number[]}
 */
function prisonAfterNDays(cells, n) {
    const step = (s) => {
        const next = new Array(s.length).fill(0);
        for (let i = 1; i + 1 < s.length; i++) next[i] = s[i - 1] === s[i + 1] ? 1 : 0;
        return next;
    };
    let state = cells.slice();
    const seen = new Map();
    let day = 0;
    while (day < n) {
        const key = state.join(',');
        if (seen.has(key)) {
            // This row already appeared on day `first`, so the rows repeat every `period` days.
            const first = seen.get(key);
            const period = day - first;
            const daysLeft = n - day;
            const remaining = daysLeft % period;
            for (let i = 0; i < remaining; i++) {
                state = step(state);
                day++;
            }
            // Day n is some whole loops after this day, so it has the same row.
            return state;
        }
        seen.set(key, day);
        state = step(state);
        day++;
    }
    return state;
}
