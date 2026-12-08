function countCommittees(men, women) {
    const choose3 = n => n * (n - 1) * (n - 2) / 6;
    return choose3(men + women) - choose3(men) - choose3(women);
}
