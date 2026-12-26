/**
 * @param {string} s
 * @return {string}
 */
function findLatestTime(s) {
    for (let minutes = 11 * 60 + 59; minutes >= 0; minutes--) {
        const hour = String(Math.floor(minutes / 60)).padStart(2, "0");
        const minute = String(minutes % 60).padStart(2, "0");
        const candidate = hour + ":" + minute;
        let matches = true;
        for (let i = 0; i < 5; i++) {
            if (s[i] !== "?" && s[i] !== candidate[i]) {
                matches = false;
            }
        }
        if (matches) {
            return candidate;
        }
    }
    return "";
}
