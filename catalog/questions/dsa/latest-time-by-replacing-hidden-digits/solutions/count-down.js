/**
 * @param {string} time
 * @return {string}
 */
function maximumTime(time) {
    for (let total = 23 * 60 + 59; total >= 0; total--) {
        const hour = String(Math.floor(total / 60)).padStart(2, "0");
        const minute = String(total % 60).padStart(2, "0");
        const candidate = hour + ":" + minute;
        let clash = -1; // the first place where a given digit differs
        for (let place = 0; place < 5; place++) {
            if (time[place] !== "?" && time[place] !== candidate[place]) {
                clash = place;
                break;
            }
        }
        if (clash === -1) {
            return candidate;
        }
    }
    return "";
}
