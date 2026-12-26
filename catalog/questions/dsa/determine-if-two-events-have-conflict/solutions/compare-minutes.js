function haveConflict(event1, event2) {
    const minutes = (time) => {
        const hour = Number(time.slice(0, 2)), minute = Number(time.slice(3, 5));
        const count = hour * 60 + minute;
        return count;
    };
    const start1 = minutes(event1[0]), end1 = minutes(event1[1]);
    const start2 = minutes(event2[0]), end2 = minutes(event2[1]);
    // The second event may lie wholly before the first, or wholly after it. Meeting at one moment is a clash, so equal times pass.
    const notBefore = start1 <= end2;
    const notAfter = start2 <= end1;
    return notBefore && notAfter;
}
