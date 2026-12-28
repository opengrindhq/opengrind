class Solution {
    public int latestTimeCatchTheBus(int[] buses, int[] passengers, int capacity) {
        int[] departures = buses.clone();
        int[] people = passengers.clone();
        Arrays.sort(departures);
        Arrays.sort(people);
        Set<Integer> taken = new HashSet<>();
        for (int p : people) taken.add(p);
        int minute = departures[departures.length - 1] + 1;
        boolean seat = false;
        while (!seat) {
            minute--;
            boolean free = !taken.contains(minute);
            if (free) {
                int[] queue = Arrays.copyOf(people, people.length + 1);
                queue[people.length] = minute;
                Arrays.sort(queue);
                int ahead = Arrays.binarySearch(queue, minute);
                int boarded = countBoarded(departures, queue, capacity);
                seat = ahead < boarded;  // the first `boarded` people in the queue get on
            }
        }
        return minute;
    }

    private int countBoarded(int[] departures, int[] queue, int capacity) {
        int boarded = 0;
        for (int bus : departures) {
            int load = 0;
            while (boarded < queue.length && queue[boarded] <= bus && load < capacity) {
                boarded++;
                load++;
            }
        }
        return boarded;
    }
}
