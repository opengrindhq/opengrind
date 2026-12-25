const HOUR_LIGHTS = [1, 2, 4, 8];
const MINUTE_LIGHTS = [1, 2, 4, 8, 16, 32];

/**
 * @param {number} turnedOn
 * @return {string[]}
 */
function readBinaryWatch(turnedOn) {
    const lights = [...HOUR_LIGHTS.map((v) => ['h', v]), ...MINUTE_LIGHTS.map((v) => ['m', v])];
    const answer = [];

    const choose = (start, left, hour, minute) => {
        if (left === 0) {
            if (hour < 12 && minute < 60) {
                answer.push(`${hour}:${String(minute).padStart(2, '0')}`);
            }
            return;
        }
        for (let i = start; i < lights.length; i++) {
            const [kind, value] = lights[i];
            if (kind === 'h') {
                choose(i + 1, left - 1, hour + value, minute);
            } else {
                choose(i + 1, left - 1, hour, minute + value);
            }
        }
    };

    choose(0, turnedOn, 0, 0);
    return answer;
}
