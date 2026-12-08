function haveConflict(event1, event2) {
    const minutes = (t) => Number(t.slice(0, 2)) * 60 + Number(t.slice(3, 5));
    const start1 = minutes(event1[0]), end1 = minutes(event1[1]);
    const start2 = minutes(event2[0]), end2 = minutes(event2[1]);
    // Both checks are needed: each event must start no later than the other one ends.
    return start1 <= end2 && start2 <= end1;
}
