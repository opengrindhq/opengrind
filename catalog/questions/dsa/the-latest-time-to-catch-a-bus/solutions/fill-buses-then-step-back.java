class Solution {
    public int latestTimeCatchTheBus(int[] buses, int[] passengers, int capacity) {
        int[] bus = buses.clone();
        int[] people = passengers.clone();
        Arrays.sort(bus);
        Arrays.sort(people);
        int boarded = 0, load = 0;
        for (int departure : bus) {
            load = 0;
            while (boarded < people.length && people[boarded] <= departure && load < capacity) {
                boarded++;
                load++;
            }
        }
        int time = load < capacity ? bus[bus.length - 1] : people[boarded - 1] - 1;
        Set<Integer> taken = new HashSet<>();
        for (int p : people) taken.add(p);
        while (taken.contains(time)) time--;
        return time;
    }
}
