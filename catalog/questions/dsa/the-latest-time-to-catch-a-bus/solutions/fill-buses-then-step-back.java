class Solution {
    public int latestTimeCatchTheBus(int[] buses, int[] passengers, int capacity) {
        int[] departures = buses.clone();
        int[] people = passengers.clone();
        Arrays.sort(departures);
        Arrays.sort(people);
        int boarded = 0, load = 0;
        for (int bus : departures) {
            load = 0;
            while (boarded < people.length && people[boarded] <= bus && load < capacity) {
                boarded++;
                load++;
            }
        }
        int time;
        if (load < capacity) {
            time = departures[departures.length - 1];  // the last bus leaves with a seat free
        } else {
            int lastOn = people[boarded - 1];  // got the last seat of the last bus
            time = lastOn - 1;
        }
        Set<Integer> taken = new HashSet<>();
        for (int p : people) taken.add(p);
        while (taken.contains(time)) time--;
        return time;
    }
}
