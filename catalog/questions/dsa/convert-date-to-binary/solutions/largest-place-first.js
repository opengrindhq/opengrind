/**
 * @param {string} date
 * @return {string}
 */
function convertDateToBinary(date) {
    const places = [2048, 1024, 512, 256, 128, 64, 32, 16, 8, 4, 2, 1];
    const texts = [];
    for (const part of date.split("-")) {
        let rest = parseInt(part, 10);
        let digits = "";
        for (const place of places) {
            if (rest >= place) {
                digits += "1";
                rest -= place;
            } else {
                digits += "0";
            }
        }
        const zeros = digits.indexOf("1"); // how many zeros stand in front
        texts.push(digits.slice(zeros));
    }
    return texts.join("-");
}
