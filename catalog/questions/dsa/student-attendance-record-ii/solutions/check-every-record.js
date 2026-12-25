function isGood(record) {
    let absences = 0;
    for (const letter of record) if (letter === "A") absences++;
    return absences < 2 && !record.includes("LLL");
}

function checkRecord(n) {
    const MOD = 1000000007;
    let count = 0;
    // past: the letters of every day but the last
    const past = new Array(n - 1).fill("A");
    while (true) {
        const kept = [];  // the letters the last day may be, after this past
        for (const today of ["A", "P", "L"]) {
            const record = past.join("") + today;
            if (isGood(record)) kept.push(today);
        }
        count += kept.length;
        // the next past: turn trailing L's back to A, then move the day before them on by one letter
        let day = n - 2;
        while (day >= 0 && past[day] === "L") past[day--] = "A";
        if (day < 0) break;
        past[day] = past[day] === "A" ? "P" : "L";
    }
    return count % MOD;
}
