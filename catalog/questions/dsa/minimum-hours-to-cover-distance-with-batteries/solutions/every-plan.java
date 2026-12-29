class Solution {
    private int distance;
    // One charge between every two walks is always enough: then no walk drops the battery.
    private int enough;

    public int minHours(int distance, int battery) {
        this.distance = distance;
        enough = distance - 1;
        return distance + plan(0, 0, battery, 0);
    }

    // The fewest charges any plan from here ends with.
    private int plan(int miles, int run, int battery, int charges) {
        if (miles == distance) return charges;
        int best = distance;
        if (run <= battery) {  // walk
            best = Math.min(best, plan(miles + 1, run + 1, battery - run, charges));
        }
        if (charges < enough) {  // charge
            best = Math.min(best, plan(miles, 0, battery + 1, charges + 1));
        }
        return best;
    }
}
