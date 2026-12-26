function reformatDate(date) {
    const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    const [dayPart, monthPart, yearPart] = date.split(" ");
    const digits = dayPart.slice(0, -2); // the suffix is always two letters
    const day = parseInt(digits, 10);
    const place = months.indexOf(monthPart); // places start at 0
    const month = place + 1;
    const monthText = toText(month);
    const dayText = toText(day);
    const answer = `${yearPart}-${monthText}-${dayText}`;
    return answer;
}

function toText(number) {
    const text = String(number).padStart(2, "0"); // a 0 in front when there is one digit
    return text;
}
