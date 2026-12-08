function reformatDate(date) {
    const months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
    const [dayPart, monthName, year] = date.split(" ");
    const day = parseInt(dayPart, 10);
    const month = months.indexOf(monthName) + 1;
    return `${year}-${String(month).padStart(2, "0")}-${String(day).padStart(2, "0")}`;
}
