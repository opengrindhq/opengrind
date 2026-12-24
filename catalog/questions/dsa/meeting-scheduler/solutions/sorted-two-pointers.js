/**
 * @param {number[][]} slots1
 * @param {number[][]} slots2
 * @param {number} duration
 * @return {number[]}
 */
function meetingScheduler(slots1, slots2, duration) {
    slots1 = [...slots1].sort((x, y) => x[0] - y[0]);
    slots2 = [...slots2].sort((x, y) => x[0] - y[0]);
    let i = 0, j = 0;
    while (i < slots1.length && j < slots2.length) {
        const first = slots1[i];
        const second = slots2[j];
        const start = Math.max(first[0], second[0]); // the later start
        const end = Math.min(first[1], second[1]); // the earlier end
        const length = end - start;
        if (length >= duration) {
            const meeting = [start, start + duration];
            return meeting;
        }
        // The slot that ends first is over before any later slot of the other person starts.
        if (first[1] < second[1]) {
            i++;
        } else {
            j++;
        }
    }
    return [];
}
