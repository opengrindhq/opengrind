function minHours(distance, battery) {
    // One charge between every two walks is always enough: then no walk drops the battery.
    const enough = distance - 1;

    // The fewest charges any plan from here ends with.
    function plan(miles, run, battery, charges) {
        if (miles === distance) return charges;
        let best = distance;
        if (run <= battery) {  // walk
            best = Math.min(best, plan(miles + 1, run + 1, battery - run, charges));
        }
        if (charges < enough) {  // charge
            best = Math.min(best, plan(miles, 0, battery + 1, charges + 1));
        }
        return best;
    }

    return distance + plan(0, 0, battery, 0);
}
